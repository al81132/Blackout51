using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

// Ferramentas de editor para o cenario Exterior (Blackout 51).
//  1) Analisar: escreve um relatorio com colisores em falta, paredes invisiveis e materiais roxos.
//  2) Corrigir colisoes: desliga as caixas de colisao "UCX_" (que tapam portas) e poe MeshCollider
//     em todos os objetos visiveis que ainda nao tinham colisao (arvores: so o tronco do LOD0).
//  3) Corrigir materiais roxos: converte para URP/Lit todos os materiais com shader nao suportado
//     (inclui os LODs das arvores que so aparecem ao longe).
// Tudo fica registado no Undo (Ctrl+Z).
public static class CorrigirCenarioExterior
{
    const string PastaMateriais = "Assets/Blackout51/MateriaisCorrigidos";
    const string CaminhoRelatorio = "Assets/Blackout51/Scripts/Editor/RelatorioCenario.txt";

    static readonly string[] RaizesIgnoradas = { "Jogador", "CanvasHUD" };

    // ---------------------------------------------------------------- MENUS

    [MenuItem("Blackout51/Cenario/1. Analisar (relatorio)")]
    static void Analisar()
    {
        var sb = new StringBuilder();
        sb.AppendLine("RELATORIO DO CENARIO " + SceneManager.GetActiveScene().name);
        sb.AppendLine();
        RelatorioColisoes(sb, false);
        RelatorioMateriais(sb, false);
        EscreverRelatorio(sb);
    }

    [MenuItem("Blackout51/Cenario/2. Corrigir colisoes")]
    static void CorrigirColisoes()
    {
        var sb = new StringBuilder();
        sb.AppendLine("CORRECAO DE COLISOES");
        sb.AppendLine();
        RelatorioColisoes(sb, true);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EscreverRelatorio(sb);
    }

    [MenuItem("Blackout51/Cenario/3. Corrigir materiais roxos")]
    static void CorrigirMateriais()
    {
        var sb = new StringBuilder();
        sb.AppendLine("CORRECAO DE MATERIAIS");
        sb.AppendLine();
        RelatorioMateriais(sb, true);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
        EscreverRelatorio(sb);
    }

    [MenuItem("Blackout51/Cenario/4. Apagar relatorio")]
    static void ApagarRelatorio()
    {
        AssetDatabase.DeleteAsset(CaminhoRelatorio);
    }

    // ---------------------------------------------------------------- OBJETOS DA CENA

    static List<GameObject> RaizesDoCenario()
    {
        var lista = new List<GameObject>();
        foreach (GameObject raiz in SceneManager.GetActiveScene().GetRootGameObjects())
        {
            if (System.Array.IndexOf(RaizesIgnoradas, raiz.name) >= 0) continue;
            if (raiz.GetComponent<Terrain>() != null) continue;
            if (raiz.GetComponent<Camera>() != null) continue;
            lista.Add(raiz);
        }
        return lista;
    }

    static bool EUCX(Transform t)
    {
        return t.name.StartsWith("UCX_");
    }

    static bool EFolhagem(Transform t)
    {
        string n = t.name.ToLowerInvariant();
        return n.Contains("leaves") || n.Contains("leaf") || n.Contains("foliage") || n.Contains("billboard");
    }

    static string Caminho(Transform t)
    {
        string c = t.name;
        while (t.parent != null)
        {
            t = t.parent;
            c = t.name + "/" + c;
        }
        return c;
    }

    // Renderers que pertencem a LODs que nao sao o LOD0 (versoes de longe das arvores)
    static HashSet<Renderer> RenderersDeLodsDistantes(GameObject raiz)
    {
        var distantes = new HashSet<Renderer>();
        foreach (LODGroup grupo in raiz.GetComponentsInChildren<LODGroup>(true))
        {
            LOD[] lods = grupo.GetLODs();
            for (int i = 1; i < lods.Length; i++)
            {
                foreach (Renderer r in lods[i].renderers)
                {
                    if (r != null) distantes.Add(r);
                }
            }
        }
        return distantes;
    }

    // Tem colisor solido (nao trigger, ativo, que nao seja UCX) no proprio objeto ou num pai?
    static bool TemColisorSolidoAcima(Transform t)
    {
        Transform atual = t;
        while (atual != null)
        {
            if (!EUCX(atual))
            {
                foreach (Collider c in atual.GetComponents<Collider>())
                {
                    if (c.enabled && !c.isTrigger) return true;
                }
            }
            atual = atual.parent;
        }
        return false;
    }

    // ---------------------------------------------------------------- COLISOES

    static void RelatorioColisoes(StringBuilder sb, bool corrigir)
    {
        int ucxDesligados = 0;
        int collidersAdicionados = 0;
        var semColisao = new List<string>();
        var invisiveis = new List<string>();

        int convexosDesligados = 0;
        int caixasTrocadas = 0;
        var grandes = new List<string>();

        foreach (GameObject raiz in RaizesDoCenario())
        {
            // 0) Colisores "gordos": convexos ou caixas que envolvem edificios inteiros (tapam portas)
            foreach (Collider c in raiz.GetComponentsInChildren<Collider>(true))
            {
                if (!c.enabled || c.isTrigger || EUCX(c.transform)) continue;
                if (c.GetComponentInParent<Rigidbody>() != null) continue;
                Vector3 tam = c.bounds.size;
                // so volumes "cheios": largos E altos E grossos (paredes, chaos e telhados finos sao normais)
                if (Mathf.Max(tam.x, tam.z) < 3f || tam.y < 1.5f || Mathf.Min(tam.x, tam.z) < 1.5f) continue;

                MeshCollider mc = c as MeshCollider;
                BoxCollider bc = c as BoxCollider;
                if (mc != null && mc.convex)
                {
                    grandes.Add(Caminho(c.transform) + "  (MeshCollider CONVEXO " + tam + ")");
                    if (corrigir)
                    {
                        Undo.RecordObject(mc, "Colisor exato");
                        mc.convex = false;
                        convexosDesligados++;
                    }
                }
                else if (bc != null && c.GetComponentsInChildren<MeshFilter>(true).Length > 0 &&
                         raiz.GetComponentInChildren<LODGroup>(true) == null)
                {
                    grandes.Add(Caminho(c.transform) + "  (BoxCollider " + tam + ")");
                    if (corrigir)
                    {
                        Undo.RecordObject(bc, "Desligar caixa de colisao");
                        bc.enabled = false;
                        caixasTrocadas++;
                    }
                }
            }

            // 1) Caixas de colisao UCX_ (envolvem a casa toda e nao deixam chegar a porta)
            foreach (Transform t in raiz.GetComponentsInChildren<Transform>(true))
            {
                if (!EUCX(t)) continue;
                foreach (Collider c in t.GetComponents<Collider>())
                {
                    if (!c.enabled) continue;
                    ucxDesligados++;
                    grandes.Add("UCX: " + Caminho(t) + " " + c.bounds.size);
                    if (corrigir)
                    {
                        Undo.RecordObject(c, "Desligar colisor UCX");
                        c.enabled = false;
                    }
                }
            }

            // 1b) MeshColliders que usam a malha UCX (caixa fechada) em vez da propria malha do objeto
            foreach (MeshCollider mc in raiz.GetComponentsInChildren<MeshCollider>(true))
            {
                if (mc.sharedMesh == null || !mc.sharedMesh.name.StartsWith("UCX_")) continue;
                if (EUCX(mc.transform)) continue; // ja tratado acima
                MeshFilter mf = mc.GetComponent<MeshFilter>();
                grandes.Add("Malha UCX no colisor de: " + Caminho(mc.transform) + " (" + mc.sharedMesh.name + ")");
                if (!corrigir) continue;
                Undo.RecordObject(mc, "Colisor com a malha real");
                if (mf != null && mf.sharedMesh != null)
                {
                    mc.sharedMesh = mf.sharedMesh;
                    mc.convex = false;
                }
                else
                {
                    mc.enabled = false;
                }
                ucxDesligados++;
            }

            // 2) Colisores sem nada visivel (paredes invisiveis)
            foreach (Collider c in raiz.GetComponentsInChildren<Collider>(true))
            {
                if (!c.enabled || c.isTrigger) continue;
                if (EUCX(c.transform)) continue;
                if (c is CharacterController || c is TerrainCollider) continue;
                if (c.GetComponentsInChildren<Renderer>(true).Length > 0) continue;
                invisiveis.Add(Caminho(c.transform) + "  (" + c.GetType().Name + ", posicao " + c.transform.position + ")");
            }

            // 3) Objetos visiveis sem colisao
            HashSet<Renderer> distantes = RenderersDeLodsDistantes(raiz);
            foreach (MeshRenderer mr in raiz.GetComponentsInChildren<MeshRenderer>(true))
            {
                Transform t = mr.transform;
                if (EUCX(t) || EFolhagem(t)) continue;
                if (distantes.Contains(mr)) continue;
                if (!mr.enabled) continue;

                MeshFilter mf = mr.GetComponent<MeshFilter>();
                if (mf == null || mf.sharedMesh == null) continue;
                if (mr.bounds.size.y < 0.03f) continue; // decalques colados ao chao
                if (TemColisorSolidoAcima(t)) continue;

                // se o UCX for desligado, o proprio objeto passa a precisar de colisao
                semColisao.Add(Caminho(t));
                if (corrigir)
                {
                    MeshCollider mc = Undo.AddComponent<MeshCollider>(t.gameObject);
                    mc.sharedMesh = mf.sharedMesh;
                    mc.convex = false;
                    collidersAdicionados++;
                }
            }
        }

        sb.AppendLine("== COLISOES ==");
        sb.AppendLine("Colisores grandes que tapam o interior: " + grandes.Count +
                      (corrigir ? "  -> convexos passados a exatos: " + convexosDesligados + ", caixas desligadas: " + caixasTrocadas : ""));
        foreach (string s in grandes) sb.AppendLine("   " + s);
        sb.AppendLine("Colisores UCX " + (corrigir ? "desligados: " : "encontrados: ") + ucxDesligados);
        sb.AppendLine("Objetos visiveis sem colisao: " + semColisao.Count + (corrigir ? "  -> MeshCollider adicionado a " + collidersAdicionados : ""));
        foreach (string s in semColisao) sb.AppendLine("   " + s);
        sb.AppendLine();
        sb.AppendLine("Colisores sem nada visivel (possiveis paredes invisiveis): " + invisiveis.Count);
        foreach (string s in invisiveis) sb.AppendLine("   " + s);
        sb.AppendLine();
    }

    // ---------------------------------------------------------------- MATERIAIS

    static bool MaterialPartido(Material m)
    {
        if (m == null) return false;
        Shader s = m.shader;
        if (s == null) return true;
        string n = s.name;
        if (n == "Hidden/InternalErrorShader") return true;
        if (ShaderUtil.ShaderHasError(s)) return true;
        if (!s.isSupported) return true;
        if (n.Contains("HDRP") || n.Contains("HDRenderPipeline")) return true; // ex.: Shader Graphs/Leaves_HDRP
        if (n.StartsWith("Universal Render Pipeline/") || n.StartsWith("Shader Graphs/")) return false;
        return n == "Standard" || n.StartsWith("Standard ") || n.StartsWith("Legacy Shaders/") ||
               n.StartsWith("Nature/") || n.StartsWith("HDRP/") || n.StartsWith("HDRenderPipeline") ||
               n.StartsWith("Autodesk Interactive") || n.StartsWith("Particles/") || n.StartsWith("Mobile/");
    }

    static void RelatorioMateriais(StringBuilder sb, bool corrigir)
    {
        // material -> objetos que o usam
        var usos = new Dictionary<Material, List<Renderer>>();
        var slotsVazios = new List<string>();

        foreach (GameObject raiz in RaizesDoCenario())
        {
            HashSet<Renderer> distantes = RenderersDeLodsDistantes(raiz);
            foreach (Renderer r in raiz.GetComponentsInChildren<Renderer>(true))
            {
                Material[] mats = r.sharedMaterials;
                for (int i = 0; i < mats.Length; i++)
                {
                    if (mats[i] == null)
                    {
                        slotsVazios.Add(Caminho(r.transform) + (distantes.Contains(r) ? "  [LOD de longe]" : ""));
                        continue;
                    }
                    if (!MaterialPartido(mats[i])) continue;
                    if (!usos.ContainsKey(mats[i])) usos[mats[i]] = new List<Renderer>();
                    if (!usos[mats[i]].Contains(r)) usos[mats[i]].Add(r);
                }
            }
        }

        sb.AppendLine("== MATERIAIS ROXOS ==");
        sb.AppendLine("Materiais com shader nao suportado: " + usos.Count);
        foreach (var par in usos)
        {
            Material m = par.Key;
            string caminho = AssetDatabase.GetAssetPath(m);
            sb.AppendLine("   " + m.name + "  | shader: " + (m.shader != null ? m.shader.name : "nenhum") + "  | " + caminho);
            int mostrados = 0;
            foreach (Renderer r in par.Value)
            {
                if (mostrados++ >= 5) { sb.AppendLine("        ..."); break; }
                sb.AppendLine("        usado em " + Caminho(r.transform));
            }

            if (corrigir && caminho.Contains("/HDRP/"))
            {
                // o pack tem o mesmo material na versao URP: trocar por esse
                Material equivalente = AssetDatabase.LoadAssetAtPath<Material>(caminho.Replace("/HDRP/", "/URP/"));
                if (equivalente != null && !MaterialPartido(equivalente))
                {
                    foreach (Renderer r in par.Value)
                    {
                        Material[] mats = r.sharedMaterials;
                        for (int i = 0; i < mats.Length; i++) if (mats[i] == m) mats[i] = equivalente;
                        Undo.RecordObject(r, "Trocar material HDRP por URP");
                        r.sharedMaterials = mats;
                    }
                    sb.AppendLine("        -> trocado pelo equivalente URP: " + AssetDatabase.GetAssetPath(equivalente));
                    continue;
                }
            }

            if (corrigir)
            {
                bool particulas = false;
                foreach (Renderer r in par.Value) if (r is ParticleSystemRenderer) particulas = true;

                Material alvo = m;
                bool editavel = caminho.StartsWith("Assets/") && caminho.EndsWith(".mat");
                if (!editavel)
                {
                    // material dentro de um FBX ou interno do Unity: cria uma copia editavel
                    if (!AssetDatabase.IsValidFolder(PastaMateriais))
                        AssetDatabase.CreateFolder("Assets/Blackout51", "MateriaisCorrigidos");
                    string novo = AssetDatabase.GenerateUniqueAssetPath(PastaMateriais + "/" + m.name + "_URP.mat");
                    alvo = new Material(m);
                    AssetDatabase.CreateAsset(alvo, novo);
                    foreach (Renderer r in par.Value)
                    {
                        Material[] mats = r.sharedMaterials;
                        for (int i = 0; i < mats.Length; i++) if (mats[i] == m) mats[i] = alvo;
                        Undo.RecordObject(r, "Trocar material");
                        r.sharedMaterials = mats;
                    }
                    sb.AppendLine("        (copia editavel criada em " + novo + ")");
                }

                string resultado = ConverterParaURP(alvo, particulas);
                sb.AppendLine("        -> " + resultado);
            }
        }
        sb.AppendLine();
        sb.AppendLine("Renderers com slot de material vazio (aparecem roxos): " + slotsVazios.Count);
        foreach (string s in slotsVazios) sb.AppendLine("   " + s);
        sb.AppendLine();

        // Diagnostico: que shaders usam as versoes de longe (LOD1+) e os sistemas de particulas
        var shadersLonge = new Dictionary<string, List<string>>();
        foreach (GameObject raiz in RaizesDoCenario())
        {
            HashSet<Renderer> distantes = RenderersDeLodsDistantes(raiz);
            foreach (Renderer r in raiz.GetComponentsInChildren<Renderer>(true))
            {
                bool interessa = distantes.Contains(r) || r is ParticleSystemRenderer || r is BillboardRenderer;
                if (!interessa) continue;
                string tipo = r is ParticleSystemRenderer ? "[particulas] " : (r is BillboardRenderer ? "[billboard] " : "[LOD longe] ");
                foreach (Material m in r.sharedMaterials)
                {
                    string chave = tipo + (m == null ? "SEM MATERIAL" :
                        m.name + " | " + (m.shader != null ? m.shader.name : "sem shader") +
                        " | suportado=" + (m.shader != null && m.shader.isSupported) +
                        " | erro=" + (m.shader != null && ShaderUtil.ShaderHasError(m.shader)) +
                        " | passes=" + (m.shader != null ? m.passCount : 0) +
                        " | " + AssetDatabase.GetAssetPath(m));
                    if (!shadersLonge.ContainsKey(chave)) shadersLonge[chave] = new List<string>();
                    if (shadersLonge[chave].Count < 3) shadersLonge[chave].Add(Caminho(r.transform));
                }
            }
        }
        sb.AppendLine("== DIAGNOSTICO: materiais dos LODs de longe e particulas ==");
        foreach (var par in shadersLonge)
        {
            sb.AppendLine("   " + par.Key);
            foreach (string s in par.Value) sb.AppendLine("        ex: " + s);
        }
        sb.AppendLine();
    }

    static Texture Procurar(Dictionary<string, Texture> t, params string[] nomes)
    {
        foreach (string n in nomes) if (t.TryGetValue(n, out Texture x)) return x;
        return null;
    }

    static string ConverterParaURP(Material mat, bool particulas)
    {
        // 1) ler tudo o que interessa ANTES de trocar o shader
        var texturas = new Dictionary<string, Texture>();
        var so = new SerializedObject(mat);
        SerializedProperty lista = so.FindProperty("m_SavedProperties.m_TexEnvs");
        for (int i = 0; i < lista.arraySize; i++)
        {
            SerializedProperty item = lista.GetArrayElementAtIndex(i);
            string nome = item.FindPropertyRelative("first").stringValue;
            Texture tex = item.FindPropertyRelative("second.m_Texture").objectReferenceValue as Texture;
            if (tex != null) texturas[nome] = tex;
        }

        Texture cor = Procurar(texturas, "_BaseMap", "_MainTex", "_BaseColorMap", "_AlbedoMap", "_Albedo",
                                         "_Diffuse", "_DiffuseMap", "_ColorMap", "_MainTexture", "_Texture", "_BaseTex");
        Texture normal = Procurar(texturas, "_BumpMap", "_NormalMap", "_Normal", "_NormalTex");
        if (cor == null)
        {
            foreach (var par in texturas)
            {
                string n = par.Key.ToLowerInvariant();
                if (n.Contains("normal") || n.Contains("bump") || n.Contains("mask") || n.Contains("rough") ||
                    n.Contains("metal") || n.Contains("occlusion") || n.Contains("height")) continue;
                cor = par.Value;
                break;
            }
        }

        Color corBase = Color.white;
        if (mat.HasProperty("_BaseColor")) corBase = mat.GetColor("_BaseColor");
        else if (mat.HasProperty("_Color")) corBase = mat.GetColor("_Color");

        float corte = 0.5f;
        bool recorte = mat.IsKeywordEnabled("_ALPHATEST_ON") ||
                       (mat.renderQueue >= 2450 && mat.renderQueue < 3000);
        foreach (string p in new[] { "_Cutoff", "_AlphaCutoff", "_AlphaClipThreshold" })
        {
            if (mat.HasProperty(p)) { corte = Mathf.Clamp(mat.GetFloat(p), 0.05f, 0.95f); }
        }
        string nomeMat = mat.name.ToLowerInvariant();
        if (nomeMat.Contains("leaf") || nomeMat.Contains("leaves") || nomeMat.Contains("foliage") ||
            nomeMat.Contains("billboard") || nomeMat.Contains("branch") || nomeMat.Contains("grass") ||
            (cor != null && cor.name.ToLowerInvariant().Contains("leaf")))
        {
            recorte = true;
        }

        // 2) trocar para URP
        Shader novo = Shader.Find(particulas ? "Universal Render Pipeline/Particles/Simple Lit"
                                             : "Universal Render Pipeline/Lit");
        if (novo == null) return "ERRO: shader URP nao encontrado";

        Undo.RecordObject(mat, "Converter material para URP");
        mat.shader = novo;

        if (cor != null)
        {
            mat.SetTexture("_BaseMap", cor);
            mat.SetColor("_BaseColor", new Color(1f, 1f, 1f, corBase.a));
        }
        else
        {
            mat.SetColor("_BaseColor", corBase);
        }
        if (normal != null && !particulas)
        {
            mat.SetTexture("_BumpMap", normal);
            mat.EnableKeyword("_NORMALMAP");
        }

        mat.SetFloat("_Surface", 0f);
        if (recorte)
        {
            mat.SetFloat("_AlphaClip", 1f);
            mat.SetFloat("_Cutoff", corte);
            mat.EnableKeyword("_ALPHATEST_ON");
            mat.SetFloat("_Cull", 0f); // folhas visiveis dos dois lados
            mat.doubleSidedGI = true;
            mat.SetOverrideTag("RenderType", "TransparentCutout");
            mat.renderQueue = (int)RenderQueue.AlphaTest;
        }
        else
        {
            mat.SetFloat("_AlphaClip", 0f);
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.SetOverrideTag("RenderType", "Opaque");
            mat.renderQueue = (int)RenderQueue.Geometry;
        }

        EditorUtility.SetDirty(mat);
        return novo.name + " | cor: " + (cor != null ? cor.name : "NENHUMA") +
               " | normal: " + (normal != null ? normal.name : "-") + (recorte ? " | recorte (folhas)" : "");
    }

    // ---------------------------------------------------------------- RELATORIO

    static void EscreverRelatorio(StringBuilder sb)
    {
        string caminhoCompleto = Path.Combine(Path.GetDirectoryName(Application.dataPath), CaminhoRelatorio);
        File.WriteAllText(caminhoCompleto, sb.ToString());
        AssetDatabase.ImportAsset(CaminhoRelatorio);
        Debug.Log("Relatorio escrito em " + CaminhoRelatorio);
    }
}

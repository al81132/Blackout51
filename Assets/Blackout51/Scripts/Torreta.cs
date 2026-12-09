using System.Collections;
using UnityEngine;

public class Torreta : MonoBehaviour
{
    [Header("Visao e Alcance")]
    public Transform olhos;
    public float alturaOlhos = 0.8f;
    public float distanciaVisao = 9f;
    [Range(10f, 360f)]
    public float anguloVisao = 110f;
    [Range(0.1f, 1f)]
    public float multiplicadorVisaoAgachado = 0.5f;

    [Header("Movimento Robotico")]
    public Transform pecaQueRoda;                    // Deixar VAZIO (None)
    public float ajusteRotacaoY = 0f;                // Ajusta se a frente do modelo estiver rodada (0, 90, -90, 180)
    public float grausPorSegundoAoMirar = 90f;       // Velocidade mecanica constante ao rodar para o jogador
    public bool fazerVarrimentoIdle = true;          // Oscila esquerda-direita a vigiar em vez de girar 360
    public float anguloVarrimento = 45f;             // Graus para cada lado (45 = 90 graus no total)
    public float velocidadeVarrimento = 1.2f;        // Rapidez da oscilacao

    [Header("Ataque")]
    public float intervaloDisparo = 1.1f;
    public float danoPorTiro = 10f;
    [Range(0f, 1f)] public float precisaoPerto = 0.85f;
    [Range(0f, 1f)] public float precisaoLonge = 0.35f;

    [Header("Efeitos e Ponta da Arma")]
    public Transform pontaArma;
    public Vector3 ajusteLocalPontaArma = new Vector3(0f, 0.85f, 0.6f);
    public ParticleSystem flashDisparo;
    public LineRenderer rastoBala;
    public AudioSource fonteAudio;
    public AudioClip somDisparo;
    public AudioClip somAlerta;

    private Animator animator;
    private Transform jogador;
    private VidaJogador vidaJogador;
    private ControloJogador controloJogador;
    private CharacterController ccJogador;

    private bool estaMorta;
    private bool estavaAVer;
    private float proximoDisparo;
    private Quaternion rotacaoInicial;
    private float tempoIdle;

    private static readonly int ParamAMirar = Animator.StringToHash("AMirar");
    private static readonly int ParamDisparar = Animator.StringToHash("Disparar");
    private static readonly int ParamMorrer = Animator.StringToHash("Morrer");

    void Start()
    {
        animator = GetComponentInChildren<Animator>();

        if (pecaQueRoda == null)
            pecaQueRoda = transform;

        rotacaoInicial = pecaQueRoda.rotation;

        if (rastoBala == null)
        {
            rastoBala = gameObject.AddComponent<LineRenderer>();
            rastoBala.startWidth = 0.07f;
            rastoBala.endWidth = 0.02f;
            rastoBala.material = new Material(Shader.Find("Sprites/Default"));
            rastoBala.startColor = new Color(1f, 0.2f, 0f, 1f);
            rastoBala.endColor = new Color(1f, 0.9f, 0.2f, 1f);
        }
        rastoBala.enabled = false;

        vidaJogador = FindAnyObjectByType<VidaJogador>();
        if (vidaJogador != null)
        {
            jogador = vidaJogador.transform;
            controloJogador = vidaJogador.GetComponent<ControloJogador>();
            ccJogador = vidaJogador.GetComponent<CharacterController>();
        }
    }

    void Update()
    {
        if (estaMorta || jogador == null) return;

        bool veJogador = VeJogador(out float distancia);

        if (veJogador)
        {
            if (!estavaAVer)
            {
                estavaAVer = true;
                proximoDisparo = Time.time + 0.65f;
                if (fonteAudio != null && somAlerta != null)
                    fonteAudio.PlayOneShot(somAlerta);
            }

            bool alinhado = VirarParaRobotico(jogador.position);

            if (alinhado && Time.time >= proximoDisparo)
            {
                Disparar(distancia);
            }
        }
        else
        {
            estavaAVer = false;

            if (fazerVarrimentoIdle)
            {
                tempoIdle += Time.deltaTime * velocidadeVarrimento;
                float anguloAtual = Mathf.Sin(tempoIdle) * anguloVarrimento;
                Quaternion alvoVarrimento = rotacaoInicial * Quaternion.Euler(0f, anguloAtual, 0f);
                pecaQueRoda.rotation = Quaternion.RotateTowards(
                    pecaQueRoda.rotation,
                    alvoVarrimento,
                    (grausPorSegundoAoMirar * 0.5f) * Time.deltaTime
                );
            }
        }

        if (TemAnimator())
            animator.SetBool(ParamAMirar, veJogador);
    }

    Vector3 PosicaoSaidaTiro()
    {
        if (pontaArma != null)
            return pontaArma.position;

        Quaternion orientacaoVisual = pecaQueRoda.rotation * Quaternion.Euler(0f, -ajusteRotacaoY, 0f);
        return transform.position + orientacaoVisual * ajusteLocalPontaArma;
    }

    Vector3 PosicaoOlhos()
    {
        if (olhos != null) return olhos.position;
        return transform.position + Vector3.up * alturaOlhos;
    }

    Vector3 AlvoNoJogador()
    {
        if (ccJogador != null)
            return ccJogador.bounds.center + Vector3.up * (ccJogador.height * 0.25f);
        return jogador.position + Vector3.up * 1.0f;
    }

    bool VeJogador(out float distancia)
    {
        Vector3 origem = PosicaoOlhos();
        Vector3 direcao = AlvoNoJogador() - origem;
        distancia = direcao.magnitude;

        float alcance = distanciaVisao;
        if (!estavaAVer && controloJogador != null && controloJogador.estaAgachado)
            alcance *= multiplicadorVisaoAgachado;

        if (distancia > alcance) return false;

        Vector3 frenteVisual = Quaternion.Euler(0f, -ajusteRotacaoY, 0f) * pecaQueRoda.forward;
        if (!estavaAVer && anguloVisao < 360f && Vector3.Angle(frenteVisual, direcao) > anguloVisao * 0.5f)
            return false;

        RaycastHit[] acertos = Physics.RaycastAll(origem, direcao.normalized, distancia + 0.5f, ~0, QueryTriggerInteraction.Ignore);
        System.Array.Sort(acertos, (a, b) => a.distance.CompareTo(b.distance));
        foreach (RaycastHit acerto in acertos)
        {
            if (acerto.transform.IsChildOf(transform)) continue;
            return acerto.collider.GetComponentInParent<VidaJogador>() != null;
        }
        return false;
    }

    bool VirarParaRobotico(Vector3 alvo)
    {
        Vector3 direcao = alvo - pecaQueRoda.position;
        direcao.y = 0f;
        if (direcao.sqrMagnitude < 0.01f) return true;

        Quaternion rotacaoAlvo = Quaternion.LookRotation(direcao) * Quaternion.Euler(0f, ajusteRotacaoY, 0f);
        pecaQueRoda.rotation = Quaternion.RotateTowards(
            pecaQueRoda.rotation,
            rotacaoAlvo,
            grausPorSegundoAoMirar * Time.deltaTime
        );

        float diferencaGraus = Quaternion.Angle(pecaQueRoda.rotation, rotacaoAlvo);
        return diferencaGraus < 12f;
    }

    void Disparar(float distancia)
    {
        proximoDisparo = Time.time + intervaloDisparo * Random.Range(0.85f, 1.15f);

        if (TemAnimator()) animator.SetTrigger(ParamDisparar);
        if (flashDisparo != null) flashDisparo.Play();
        if (fonteAudio != null && somDisparo != null) fonteAudio.PlayOneShot(somDisparo);

        float t = Mathf.InverseLerp(2f, distanciaVisao, distancia);
        float precisao = Mathf.Lerp(precisaoPerto, precisaoLonge, t);
        if (controloJogador != null && controloJogador.estaAgachado)
            precisao *= 0.75f;

        Vector3 alvo = AlvoNoJogador();
        bool acertou = Random.value < precisao;
        if (acertou)
        {
            vidaJogador.ReceberDano(danoPorTiro);
        }
        else
        {
            alvo += Random.insideUnitSphere * 1.5f;
        }

        Vector3 inicio = PosicaoSaidaTiro();
        StartCoroutine(MostrarRasto(inicio, alvo));
    }

    IEnumerator MostrarRasto(Vector3 inicio, Vector3 fim)
    {
        if (rastoBala == null) yield break;
        rastoBala.SetPosition(0, inicio);
        rastoBala.SetPosition(1, fim);
        rastoBala.enabled = true;
        yield return new WaitForSeconds(0.1f);
        rastoBala.enabled = false;
    }

    public void ReceberAlerta()
    {
        if (estaMorta || jogador == null) return;
        if (!estavaAVer)
        {
            estavaAVer = true;
            proximoDisparo = Time.time + 0.7f;
        }
    }

    public void Morrer()
    {
        estaMorta = true;
        if (TemAnimator())
        {
            animator.SetBool(ParamAMirar, false);
            animator.SetTrigger(ParamMorrer);
        }
        foreach (Collider c in GetComponentsInChildren<Collider>())
            c.enabled = false;
    }

    bool TemAnimator()
    {
        return animator != null && animator.runtimeAnimatorController != null;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, distanciaVisao);
    }
}
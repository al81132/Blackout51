using System.Collections;
using UnityEngine;
using UnityEngine.AI;

// Inimigo "cacador": patrulha com NavMesh, ve o jogador (distancia + angulo + linha de visao),
// persegue-o, para a distancia de tiro, mira e dispara. Se perder o jogador de vista durante
// algum tempo, vai ao ultimo sitio onde o viu e volta a patrulhar.
// Quando ve o jogador (ou leva um tiro) dispara o alarme global.
// Vai no objeto raiz do inimigo, junto com NavMeshAgent, VidaInimigo, Animator e um CapsuleCollider.
//
// Parametros que o Animator Controller tem de ter (nomes exatos):
//   Velocidade (Float)  -> 0 = parado/a mirar, ~2 = andar, ~4 = correr
//   AMirar     (Bool)   -> true enquanto esta parado a disparar
//   Disparar   (Trigger)-> cada tiro (animacao de recuo/disparo)
//   Morrer     (Trigger)-> animacao de morte
[RequireComponent(typeof(NavMeshAgent))]
public class RoboCacador : MonoBehaviour
{
    public enum Estado { Patrulha, Perseguicao, Ataque, Morto }

    [Header("Estado atual (so para ver no Inspector)")]
    public Estado estadoAtual = Estado.Patrulha;

    [Header("Patrulha")]
    public Transform[] pontosPatrulha;        // vazio = anda por sitios aleatorios a volta do ponto inicial
    public float raioPatrulhaAleatoria = 20f;
    public float velocidadePatrulha = 1.8f;
    public float esperaEmCadaPonto = 2f;

    [Header("Visao")]
    public Transform olhos;                   // vazio = usa a posicao do inimigo + alturaOlhos
    public float alturaOlhos = 1.6f;
    public float distanciaVisao = 30f;
    public float anguloVisao = 120f;
    [Range(0.1f, 1f)]
    public float multiplicadorVisaoAgachado = 0.5f;  // agachado, o jogador so e visto a metade da distancia

    [Header("Perseguicao")]
    public float velocidadePerseguicao = 4f;
    public float tempoAtePerderRasto = 5f;

    [Header("Ataque")]
    public float distanciaDisparo = 18f;
    public float intervaloDisparo = 0.7f;
    public float danoPorTiro = 8f;
    [Range(0f, 1f)] public float precisaoPerto = 0.8f;   // probabilidade de acertar a curta distancia
    [Range(0f, 1f)] public float precisaoLonge = 0.3f;   // probabilidade de acertar a distanciaDisparo
    public float velocidadeRotacao = 6f;

    [Header("Efeitos (opcionais)")]
    public Transform pontaArma;
    public ParticleSystem flashDisparo;
    public LineRenderer rastoBala;            // linha curta que mostra o tiro
    public AudioSource fonteAudio;
    public AudioClip somDisparo;
    public AudioClip somAlerta;

    private NavMeshAgent agente;
    private Animator animator;
    private Transform jogador;
    private VidaJogador vidaJogador;
    private ControloJogador controloJogador;
    private CharacterController ccJogador;

    private Vector3 posicaoInicial;
    private int indicePonto;
    private float fimEspera;
    private Vector3 ultimaPosicaoConhecida;
    private float fimRasto;
    private float proximoDisparo;

    private static readonly int ParamVelocidade = Animator.StringToHash("Velocidade");
    private static readonly int ParamAMirar = Animator.StringToHash("AMirar");
    private static readonly int ParamDisparar = Animator.StringToHash("Disparar");
    private static readonly int ParamMorrer = Animator.StringToHash("Morrer");

    void Start()
    {
        agente = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();
        posicaoInicial = transform.position;

        vidaJogador = FindAnyObjectByType<VidaJogador>();
        if (vidaJogador != null)
        {
            jogador = vidaJogador.transform;
            controloJogador = vidaJogador.GetComponent<ControloJogador>();
            ccJogador = vidaJogador.GetComponent<CharacterController>();
        }

        if (rastoBala != null)
        {
            rastoBala.enabled = false;
        }

        IrParaProximoPonto();
    }

    void Update()
    {
        if (estadoAtual == Estado.Morto || jogador == null)
        {
            return;
        }

        // Sem NavMesh por baixo (ainda nao foi feito o Bake) nao se pode mexer
        if (!agente.enabled || !agente.isOnNavMesh)
        {
            return;
        }

        bool veJogador = VeJogador(out float distancia);
        if (veJogador)
        {
            ultimaPosicaoConhecida = jogador.position;
            fimRasto = Time.time + tempoAtePerderRasto;
        }

        switch (estadoAtual)
        {
            case Estado.Patrulha:
                if (veJogador)
                {
                    ReceberAlerta();
                }
                else
                {
                    Patrulhar();
                }
                break;

            case Estado.Perseguicao:
                if (veJogador && distancia <= distanciaDisparo)
                {
                    MudarEstado(Estado.Ataque);
                }
                else if (Time.time > fimRasto)
                {
                    MudarEstado(Estado.Patrulha);
                    IrParaProximoPonto();
                }
                else
                {
                    // Enquanto o ve, segue-o em tempo real; senao vai ao ultimo sitio onde o viu
                    Vector3 destino = veJogador ? jogador.position : ultimaPosicaoConhecida;
                    if (NavMesh.SamplePosition(destino, out NavMeshHit noChao, 4f, NavMesh.AllAreas))
                    {
                        destino = noChao.position;
                    }
                    agente.SetDestination(destino);
                }
                break;

            case Estado.Ataque:
                if (!veJogador || distancia > distanciaDisparo * 1.15f)
                {
                    MudarEstado(Estado.Perseguicao);
                }
                else
                {
                    VirarPara(jogador.position);
                    if (Time.time >= proximoDisparo)
                    {
                        Disparar(distancia);
                    }
                }
                break;
        }

        AtualizarAnimator();
    }

    // ---------- ESTADOS ----------

    void MudarEstado(Estado novo)
    {
        estadoAtual = novo;
        if (!agente.isOnNavMesh)
        {
            return;
        }

        bool atacar = novo == Estado.Ataque;
        agente.isStopped = atacar;
        agente.updateRotation = !atacar;          // a atacar, roda o corpo a mao para o jogador
        agente.speed = novo == Estado.Patrulha ? velocidadePatrulha : velocidadePerseguicao;

        if (atacar)
        {
            agente.ResetPath();
            proximoDisparo = Time.time + 0.4f;    // pequeno atraso a apontar antes do 1.o tiro
        }
    }

    // Chamado quando ve o jogador ou quando leva um tiro
    public void ReceberAlerta()
    {
        if (estadoAtual == Estado.Morto)
        {
            return;
        }

        if (jogador != null)
        {
            ultimaPosicaoConhecida = jogador.position;
            fimRasto = Time.time + tempoAtePerderRasto;
        }

        if (estadoAtual == Estado.Patrulha)
        {
            if (fonteAudio != null && somAlerta != null)
            {
                fonteAudio.PlayOneShot(somAlerta);
            }

            // Ser detetado dispara o alarme global
            AlarmeGlobal alarme = FindAnyObjectByType<AlarmeGlobal>();
            if (alarme != null)
            {
                alarme.Ativar();
            }

            MudarEstado(Estado.Perseguicao);
        }
    }

    public void Morrer()
    {
        estadoAtual = Estado.Morto;

        if (agente.isOnNavMesh)
        {
            agente.isStopped = true;
        }
        agente.enabled = false;

        if (TemAnimator())
        {
            animator.SetBool(ParamAMirar, false);
            animator.SetTrigger(ParamMorrer);
        }

        // O corpo deixa de bloquear o jogador
        foreach (Collider c in GetComponentsInChildren<Collider>())
        {
            c.enabled = false;
        }
    }

    // ---------- PATRULHA ----------

    void Patrulhar()
    {
        if (agente.pathPending || agente.remainingDistance > agente.stoppingDistance + 0.2f)
        {
            fimEspera = Time.time + esperaEmCadaPonto;
            return;
        }

        // Chegou ao ponto: espera um bocado e segue para o proximo
        if (Time.time >= fimEspera)
        {
            IrParaProximoPonto();
        }
    }

    void IrParaProximoPonto()
    {
        if (!agente.isOnNavMesh)
        {
            return;
        }

        agente.speed = velocidadePatrulha;
        agente.isStopped = false;
        agente.updateRotation = true;

        if (pontosPatrulha != null && pontosPatrulha.Length > 0)
        {
            agente.SetDestination(pontosPatrulha[indicePonto].position);
            indicePonto = (indicePonto + 1) % pontosPatrulha.Length;
            return;
        }

        // Sem pontos definidos: escolhe um sitio aleatorio do NavMesh perto do ponto inicial
        for (int tentativa = 0; tentativa < 10; tentativa++)
        {
            Vector3 aleatorio = posicaoInicial + Random.insideUnitSphere * raioPatrulhaAleatoria;
            if (NavMesh.SamplePosition(aleatorio, out NavMeshHit ponto, 3f, NavMesh.AllAreas))
            {
                agente.SetDestination(ponto.position);
                return;
            }
        }
    }

    // ---------- VISAO ----------

    Vector3 PosicaoOlhos()
    {
        return olhos != null ? olhos.position : transform.position + Vector3.up * alturaOlhos;
    }

    // Peito do jogador, a partir da capsula do CharacterController (de pe ou agachado)
    Vector3 AlvoNoJogador()
    {
        if (ccJogador != null)
        {
            return ccJogador.bounds.center + Vector3.up * (ccJogador.height * 0.25f);
        }
        return jogador.position + Vector3.up * 1.0f;
    }

    bool VeJogador(out float distancia)
    {
        Vector3 origem = PosicaoOlhos();
        Vector3 direcao = AlvoNoJogador() - origem;
        distancia = direcao.magnitude;

        // A patrulhar ve menos longe se o jogador estiver agachado e so ve para a frente.
        // Depois de alertado, segue-o em qualquer direcao ate a distancia toda.
        bool alertado = estadoAtual != Estado.Patrulha;
        float alcance = distanciaVisao;
        if (!alertado && controloJogador != null && controloJogador.estaAgachado)
        {
            alcance *= multiplicadorVisaoAgachado;
        }

        if (distancia > alcance)
        {
            return false;
        }
        if (!alertado && Vector3.Angle(transform.forward, direcao) > anguloVisao * 0.5f)
        {
            return false;
        }

        // Linha de visao: a primeira coisa que o raio toca (ignorando o proprio inimigo) tem de ser o jogador
        RaycastHit[] acertos = Physics.RaycastAll(origem, direcao.normalized, distancia + 0.5f, ~0, QueryTriggerInteraction.Ignore);
        System.Array.Sort(acertos, (a, b) => a.distance.CompareTo(b.distance));
        foreach (RaycastHit acerto in acertos)
        {
            if (acerto.transform.IsChildOf(transform))
            {
                continue;
            }
            return acerto.collider.GetComponentInParent<VidaJogador>() != null;
        }
        return false;
    }

    // ---------- ATAQUE ----------

    void VirarPara(Vector3 alvo)
    {
        Vector3 direcao = alvo - transform.position;
        direcao.y = 0f;
        if (direcao.sqrMagnitude < 0.01f)
        {
            return;
        }
        Quaternion rotacaoAlvo = Quaternion.LookRotation(direcao);
        transform.rotation = Quaternion.Slerp(transform.rotation, rotacaoAlvo, velocidadeRotacao * Time.deltaTime);
    }

    void Disparar(float distancia)
    {
        proximoDisparo = Time.time + intervaloDisparo * Random.Range(0.85f, 1.15f);

        if (TemAnimator())
        {
            animator.SetTrigger(ParamDisparar);
        }
        if (flashDisparo != null)
        {
            flashDisparo.Play();
        }
        if (fonteAudio != null && somDisparo != null)
        {
            fonteAudio.PlayOneShot(somDisparo);
        }

        // Quanto mais longe, menos acerta; agachado tambem e mais dificil de acertar
        float t = Mathf.InverseLerp(3f, distanciaDisparo, distancia);
        float precisao = Mathf.Lerp(precisaoPerto, precisaoLonge, t);
        if (controloJogador != null && controloJogador.estaAgachado)
        {
            precisao *= 0.75f;
        }

        Vector3 alvo = AlvoNoJogador();
        bool acertou = Random.value < precisao;
        if (acertou)
        {
            vidaJogador.ReceberDano(danoPorTiro);
        }
        else
        {
            alvo += Random.insideUnitSphere * 1.5f;   // o tiro passa ao lado
        }

        if (rastoBala != null)
        {
            Vector3 inicio = pontaArma != null ? pontaArma.position : PosicaoOlhos();
            StartCoroutine(MostrarRasto(inicio, alvo));
        }
    }

    IEnumerator MostrarRasto(Vector3 inicio, Vector3 fim)
    {
        rastoBala.SetPosition(0, inicio);
        rastoBala.SetPosition(1, fim);
        rastoBala.enabled = true;
        yield return new WaitForSeconds(0.05f);
        rastoBala.enabled = false;
    }

    // ---------- ANIMACOES ----------

    bool TemAnimator()
    {
        return animator != null && animator.runtimeAnimatorController != null;
    }

    void AtualizarAnimator()
    {
        if (!TemAnimator())
        {
            return;
        }
        animator.SetFloat(ParamVelocidade, agente.velocity.magnitude, 0.1f, Time.deltaTime);
        animator.SetBool(ParamAMirar, estadoAtual == Estado.Ataque);
    }

    // Desenha no Scene View o alcance de visao e de tiro (so no editor)
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, distanciaVisao);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, distanciaDisparo);
    }
}
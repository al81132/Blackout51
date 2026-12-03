using UnityEngine;
using UnityEngine.InputSystem;

// Arma do jogador.
// - Botão esquerdo do rato (ação "Attack"): dispara um tiro. Gasta uma bala do inventário,
//   faz a animação de recuo (trigger "TriggerDisparar"), toca o som do tiro e lança um raio
//   a partir do centro da câmara. Se o raio acertar num caçador, tira-lhe vida (VidaInimigo).
// - Tecla R (ação "Recarregar"): troca o carregador (gasta um carregador do inventário)
//   e faz a animação de recarregar (trigger "TriggerRecarregar"). Durante a recarga não dispara.
// Vai no objeto Arma (filho da CameraJogador), junto com um Animator e um AudioSource.
// Nota: o método chama-se RecarregarArma (e não OnRecarregar) porque o PlayerInput do Jogador
// envia mensagens "On" + nome da ação a todos os scripts do Jogador.
public class ArmaJogador : MonoBehaviour
{
    public InputActionReference dispararAction;
    public InputActionReference recarregarAction;
    public Transform cameraJogador;
    public float dano = 25f;
    public float alcance = 60f;
    public float tempoEntreTiros = 0.3f;
    public float tempoRecarregar = 1.2f;

    private Animator anim;
    private AudioSource somTiro;
    private InventarioJogador inventario;
    private ControloJogador controlo;
    private MensagensHUD mensagens;
    private float proximoTiro = 0f;
    private bool estaARecarregar = false;

    void Start()
    {
        anim = GetComponent<Animator>();
        somTiro = GetComponent<AudioSource>();
        inventario = GetComponentInParent<InventarioJogador>();
        controlo = GetComponentInParent<ControloJogador>();
        mensagens = FindAnyObjectByType<MensagensHUD>();

        dispararAction.action.performed += OnDisparar;
        dispararAction.action.Enable();

        recarregarAction.action.performed += RecarregarArma;
        recarregarAction.action.Enable();
    }

    void OnDestroy()
    {
        dispararAction.action.performed -= OnDisparar;
        recarregarAction.action.performed -= RecarregarArma;
    }

    void OnDisparar(InputAction.CallbackContext context)
    {
        // Não dispara quando o jogador está parado (por exemplo, dentro do elevador) nem a recarregar
        if (!controlo.enabled || estaARecarregar)
        {
            return;
        }

        // Espera entre tiros
        if (Time.time < proximoTiro)
        {
            return;
        }

        if (inventario.municao <= 0)
        {
            mensagens.MostrarMensagem("Sem munição: carrega em R para recarregar");
            return;
        }

        proximoTiro = Time.time + tempoEntreTiros;
        inventario.GastarMunicao();
        anim.SetTrigger("TriggerDisparar");
        somTiro.Play();

        // Raio a partir do centro do ecrã; ignora as zonas Is Trigger (baús, leitor, elevador...)
        RaycastHit acerto;
        if (Physics.Raycast(cameraJogador.position, cameraJogador.forward, out acerto, alcance, ~0, QueryTriggerInteraction.Ignore))
        {
            VidaInimigo vidaInimigo = acerto.collider.GetComponentInParent<VidaInimigo>();
            if (vidaInimigo != null)
            {
                vidaInimigo.ReceberDano(dano);
            }
        }
    }

    void RecarregarArma(InputAction.CallbackContext context)
    {
        if (!controlo.enabled || estaARecarregar)
        {
            return;
        }

        // O inventário diz se há carregadores e se a arma precisa de ser recarregada
        if (inventario.Recarregar())
        {
            estaARecarregar = true;
            anim.SetTrigger("TriggerRecarregar");
            mensagens.MostrarMensagem("A recarregar...");
            Invoke("FimRecarregar", tempoRecarregar);
        }
    }

    void FimRecarregar()
    {
        estaARecarregar = false;
    }
}

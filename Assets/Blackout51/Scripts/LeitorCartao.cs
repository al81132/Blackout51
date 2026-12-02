using UnityEngine;
using UnityEngine.InputSystem;

// Leitor de cartão ao lado da porta blindada do bunker.
// Com o cartão de acesso, a tecla E abre a porta (Animator da porta, trigger "TriggerAbrirPorta"),
// o ecrã fica verde, toca o bip de acesso autorizado e o som da porta.
// Sem cartão, o ecrã fica vermelho, toca o bip de erro e aparece "Acesso negado".
// Precisa de um BoxCollider (Is Trigger), de um Rigidbody (Is Kinematic) e de um AudioSource.
public class LeitorCartao : MonoBehaviour
{
    public InputActionReference interagirAction;
    public Animator animPorta;
    public Renderer ecra;
    public Material materialAceite;
    public Material materialNegado;

    public AudioClip somAceite;
    public AudioClip somNegado;
    public AudioSource somPorta;

    private AudioSource audioLeitor;
    private bool estaDentroDoCollider = false;
    private bool portaAberta = false;
    private InventarioJogador inventario;
    private MensagensHUD mensagens;

    void Start()
    {
        audioLeitor = GetComponent<AudioSource>();
        mensagens = FindAnyObjectByType<MensagensHUD>();

        interagirAction.action.performed += OnInteragir;
        interagirAction.action.Enable();
    }

    void OnDestroy()
    {
        interagirAction.action.performed -= OnInteragir;
    }

    void OnInteragir(InputAction.CallbackContext context)
    {
        if (!estaDentroDoCollider || portaAberta || inventario == null)
        {
            return;
        }

        if (inventario.temCartaoAcesso)
        {
            portaAberta = true;
            ecra.material = materialAceite;
            audioLeitor.PlayOneShot(somAceite);
            animPorta.SetTrigger("TriggerAbrirPorta");
            somPorta.Play();
            mensagens.MostrarMensagem("Acesso autorizado");
        }
        else
        {
            ecra.material = materialNegado;
            audioLeitor.PlayOneShot(somNegado);
            mensagens.MostrarMensagem("Acesso negado: precisas do cartão de acesso");
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.name == "Jogador")
        {
            estaDentroDoCollider = true;
            inventario = other.GetComponent<InventarioJogador>();
            if (!portaAberta)
            {
                mensagens.MostrarMensagem("Carrega em E para usar o leitor de cartão");
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.name == "Jogador")
        {
            estaDentroDoCollider = false;
        }
    }
}
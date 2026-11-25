using UnityEngine;
using UnityEngine.InputSystem;

// Leitor de cartão ao lado da porta blindada do bunker.
// Com o cartão de acesso, a tecla E abre a porta (Animator da porta, trigger "TriggerAbrirPorta")
// e o ecrã fica verde; sem cartão, o ecrã fica vermelho e aparece "Acesso negado".
// Precisa de um BoxCollider (Is Trigger) e de um Rigidbody (Is Kinematic).
public class LeitorCartao : MonoBehaviour
{
    public InputActionReference interagirAction;
    public Animator animPorta;
    public Renderer ecra;
    public Material materialAceite;
    public Material materialNegado;

    private bool estaDentroDoCollider = false;
    private bool portaAberta = false;
    private InventarioJogador inventario;
    private MensagensHUD mensagens;

    void Start()
    {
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
            animPorta.SetTrigger("TriggerAbrirPorta");
            mensagens.MostrarMensagem("Acesso autorizado");
        }
        else
        {
            ecra.material = materialNegado;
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

using UnityEngine;
using UnityEngine.InputSystem;

// Abre a porta industrial do fundo da primeira sala com a tecla E (como a escotilha do tutorial 3).
// A porta tem um Animator (PortaIndustrialController) com o trigger "TriggerAbrirPorta",
// um BoxCollider (Is Trigger), um Rigidbody (Is Kinematic) e um AudioSource com o som da porta.
// Se "trancada" estiver ligado no Inspector, a porta só abre depois de um gerador a desbloquear.
public class AbrirPortaIndustrial : MonoBehaviour
{
    public InputActionReference interagirAction;
    public bool trancada = false;

    private Animator anim;
    private AudioSource som;
    private bool estaDentroDoCollider = false;
    private bool aberta = false;
    private MensagensHUD mensagens;

    void Start()
    {
        anim = GetComponent<Animator>();
        som = GetComponent<AudioSource>();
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
        if (estaDentroDoCollider && !aberta)
        {
            if (trancada)
            {
                mensagens.MostrarMensagem("A porta está trancada");
                return;
            }

            aberta = true;
            anim.SetTrigger("TriggerAbrirPorta");
            som.Play();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.name == "Jogador")
        {
            estaDentroDoCollider = true;
            if (trancada)
            {
                mensagens.MostrarMensagem("A porta está trancada");
            }
            else if (!aberta)
            {
                mensagens.MostrarMensagem("Carrega em E para abrir a porta");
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

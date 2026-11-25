using UnityEngine;
using UnityEngine.InputSystem;

// Abre o baú com a tecla E (como a escotilha do tutorial 3).
// O baú tem um Animator (BauController) com o trigger "TriggerAbrirBau",
// um BoxCollider (Is Trigger) e um Rigidbody (Is Kinematic).
// O conteúdo (munição ou cartão) começa desativado e aparece quando o baú abre.
public class AbrirBau : MonoBehaviour
{
    public InputActionReference interagirAction;
    public GameObject conteudo;

    private Animator anim;
    private bool estaDentroDoCollider = false;
    private bool aberto = false;
    private MensagensHUD mensagens;

    void Start()
    {
        anim = GetComponent<Animator>();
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
        if (estaDentroDoCollider && !aberto)
        {
            aberto = true;
            anim.SetTrigger("TriggerAbrirBau");

            if (conteudo != null)
            {
                conteudo.SetActive(true);
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.name == "Jogador")
        {
            estaDentroDoCollider = true;
            if (!aberto)
            {
                mensagens.MostrarMensagem("Carrega em E para abrir o baú");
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

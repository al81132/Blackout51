using UnityEngine;
using UnityEngine.InputSystem;

// Abre o baú com a tecla E (como a escotilha do tutorial 3).
// O baú tem um Animator (BauController) com o trigger "TriggerAbrirBau",
// um BoxCollider (Is Trigger), um Rigidbody (Is Kinematic) e um AudioSource com o som do baú.
// O som é parado ao fim de "duracaoSom" segundos, para acabar ao mesmo tempo que a tampa.
// O conteúdo (munição ou cartão) começa desativado e aparece quando o baú abre.
public class AbrirBau : MonoBehaviour
{
    public InputActionReference interagirAction;
    public GameObject conteudo;
    public float duracaoSom = 1f;

    private Animator anim;
    private AudioSource som;
    private bool estaDentroDoCollider = false;
    private bool aberto = false;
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
        if (estaDentroDoCollider && !aberto)
        {
            aberto = true;
            anim.SetTrigger("TriggerAbrirBau");
            som.Play();

            // Pára o som quando a tampa acaba de abrir
            Invoke("PararSom", duracaoSom);

            if (conteudo != null)
            {
                conteudo.SetActive(true);
            }
        }
    }

    void PararSom()
    {
        som.Stop();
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
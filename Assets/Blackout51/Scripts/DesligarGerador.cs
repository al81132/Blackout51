using UnityEngine;
using UnityEngine.InputSystem;

public class DesligarGerador : MonoBehaviour
{
    public InputActionReference interagirAction;
    public Light luzGerador;
    public AudioClip somDesligar;
    public AbrirPortaIndustrial portaDesbloquear;

    [Header("Lasers ou objetos a desligar com este gerador")]
    public GameObject[] objetosDesligar;

    private Animator anim;
    private AudioSource som;
    private bool estaDentroDoCollider = false;
    private bool desligado = false;
    private MensagensHUD mensagens;
    private ContadorGeradores contador;

    void Start()
    {
        anim = GetComponent<Animator>();
        som = GetComponent<AudioSource>();
        mensagens = FindAnyObjectByType<MensagensHUD>();
        contador = FindAnyObjectByType<ContadorGeradores>();

        if (interagirAction != null)
        {
            interagirAction.action.performed += OnInteragir;
            interagirAction.action.Enable();
        }
    }

    void OnDestroy()
    {
        if (interagirAction != null)
        {
            interagirAction.action.performed -= OnInteragir;
        }
    }

    void OnInteragir(InputAction.CallbackContext context)
    {
        if (estaDentroDoCollider && !desligado)
        {
            desligado = true;
            if (anim != null) anim.SetTrigger("TriggerDesligar");
            if (luzGerador != null) luzGerador.enabled = false;
            if (som != null)
            {
                som.Stop();
                if (somDesligar != null) som.PlayOneShot(somDesligar);
            }

            // Desliga os lasers das camaras associados a este gerador
            if (objetosDesligar != null)
            {
                foreach (GameObject obj in objetosDesligar)
                {
                    if (obj != null)
                    {
                        obj.SetActive(false);
                    }
                }
            }

            if (contador != null) contador.GeradorDesligado();

            if (portaDesbloquear != null)
            {
                portaDesbloquear.trancada = false;
                if (mensagens != null)
                    mensagens.MostrarMensagem("Gerador desligado. Uma porta foi desbloqueada");
            }

            // Desligar um gerador dispara o alarme global
            AlarmeGlobal alarme = FindAnyObjectByType<AlarmeGlobal>();
            if (alarme != null)
            {
                alarme.Ativar();
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<VidaJogador>() != null)
        {
            estaDentroDoCollider = true;
            if (!desligado && mensagens != null)
            {
                mensagens.MostrarMensagem("Carrega em E para desligar o gerador");
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.GetComponentInParent<VidaJogador>() != null)
        {
            estaDentroDoCollider = false;
        }
    }
}
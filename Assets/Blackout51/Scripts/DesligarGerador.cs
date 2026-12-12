using UnityEngine;
using UnityEngine.InputSystem;

// Gerador das salas do bunker. Com a tecla E o jogador desliga-o:
// - animação: o Animator (GeradorController) passa de "GeradorLigado" (a vibrar) para "GeradorDesligar"
//   (a alavanca desce e a vibração pára) com o trigger "TriggerDesligar";
// - luz: a luz verde do gerador apaga-se;
// - som: o som de funcionamento pára e toca o som de desligar.
// No fim avisa o ContadorGeradores, que atualiza o HUD, e desbloqueia a porta seguinte (se houver).
// Ao desligar um gerador, dispara também o alarme global.
// Precisa de um BoxCollider (Is Trigger), de um Rigidbody (Is Kinematic) e de um AudioSource (som em loop).
public class DesligarGerador : MonoBehaviour
{
    public InputActionReference interagirAction;
    public Light luzGerador;
    public AudioClip somDesligar;
    public AbrirPortaIndustrial portaDesbloquear;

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

        interagirAction.action.performed += OnInteragir;
        interagirAction.action.Enable();
    }

    void OnDestroy()
    {
        interagirAction.action.performed -= OnInteragir;
    }

    void OnInteragir(InputAction.CallbackContext context)
    {
        if (estaDentroDoCollider && !desligado)
        {
            desligado = true;
            anim.SetTrigger("TriggerDesligar");
            luzGerador.enabled = false;
            som.Stop();
            som.PlayOneShot(somDesligar);
            contador.GeradorDesligado();

            if (portaDesbloquear != null)
            {
                portaDesbloquear.trancada = false;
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
        if (other.name == "Jogador")
        {
            estaDentroDoCollider = true;
            if (!desligado)
            {
                mensagens.MostrarMensagem("Carrega em E para desligar o gerador");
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
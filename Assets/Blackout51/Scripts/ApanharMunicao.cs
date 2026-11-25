using UnityEngine;
using UnityEngine.InputSystem;

// Caixa de munição que se apanha com a tecla E.
// Precisa de um BoxCollider (Is Trigger) e de um Rigidbody (Is Kinematic).
public class ApanharMunicao : MonoBehaviour
{
    public InputActionReference interagirAction;
    public int quantidade = 30;

    private bool estaDentroDoCollider = false;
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
        if (estaDentroDoCollider && inventario != null)
        {
            inventario.AdicionarMunicao(quantidade);
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.name == "Jogador")
        {
            estaDentroDoCollider = true;
            inventario = other.GetComponent<InventarioJogador>();
            mensagens.MostrarMensagem("Carrega em E para apanhar a munição");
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

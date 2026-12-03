using UnityEngine;
using UnityEngine.InputSystem;

// Kit de vida que se apanha com a tecla E e fica guardado no inventário (máximo 3).
// Usa-se depois com a tecla H (ver InventarioJogador).
// Se o inventário já tiver 3 kits, o kit fica no sítio.
// Precisa de um BoxCollider (Is Trigger) e de um Rigidbody (Is Kinematic).
public class ApanharVida : MonoBehaviour
{
    public InputActionReference interagirAction;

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
            if (inventario.ApanharKitVida())
            {
                Destroy(gameObject);
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.name == "Jogador")
        {
            estaDentroDoCollider = true;
            inventario = other.GetComponent<InventarioJogador>();
            mensagens.MostrarMensagem("Carrega em E para apanhar o kit de vida");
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

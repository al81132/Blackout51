using UnityEngine;
using UnityEngine.InputSystem;

// Carregador de munição que se apanha com a tecla E e fica guardado no inventário (máximo 3).
// Se o inventário já tiver 3 carregadores, o carregador fica no sítio.
// Precisa de um BoxCollider (Is Trigger) e de um Rigidbody (Is Kinematic).
public class ApanharMunicao : MonoBehaviour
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
            if (inventario.ApanharCarregador())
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
            mensagens.MostrarMensagem("Carrega em E para apanhar o carregador");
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

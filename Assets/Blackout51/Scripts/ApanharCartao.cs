using UnityEngine;
using UnityEngine.InputSystem;

// Cartão de acesso que se apanha com a tecla E.
// Precisa de um BoxCollider (Is Trigger) e de um Rigidbody (Is Kinematic).
public class ApanharCartao : MonoBehaviour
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
            inventario.ApanharCartao();
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.name == "Jogador")
        {
            estaDentroDoCollider = true;
            inventario = other.GetComponent<InventarioJogador>();
            mensagens.MostrarMensagem("Carrega em E para apanhar o cartão de acesso");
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

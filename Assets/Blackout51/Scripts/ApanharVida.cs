using UnityEngine;
using UnityEngine.InputSystem;

public class ApanharVida : MonoBehaviour
{
    public InputActionReference interagirAction;

    private bool estaDentroDoCollider = false;
    private InventarioJogador inventario;
    private MensagensHUD mensagens;

    void Start()
    {
        mensagens = FindAnyObjectByType<MensagensHUD>();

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
        InventarioJogador inv = other.GetComponentInParent<InventarioJogador>();
        if (inv != null)
        {
            estaDentroDoCollider = true;
            inventario = inv;
            if (mensagens != null)
                mensagens.MostrarMensagem("Carrega em E para apanhar o kit de vida");
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.GetComponentInParent<InventarioJogador>() != null)
        {
            estaDentroDoCollider = false;
        }
    }
}
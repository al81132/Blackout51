using UnityEngine;
using UnityEngine.InputSystem;

// Inventário simples do agente: munição da arma, carregadores, kits de vida e cartão de acesso.
// - A arma (ArmaJogador) gasta uma bala por tiro com GastarMunicao() e recarrega com Recarregar().
// - Guarda no máximo 3 carregadores e 3 kits de vida.
// - Com a tecla H (ação "UsarKit") usa um kit de vida.
// Vai no Jogador.
// Nota: o método chama-se UsarKit (e não OnUsarKit) porque o PlayerInput do Jogador
// envia mensagens "On" + nome da ação a todos os scripts do Jogador.
public class InventarioJogador : MonoBehaviour
{
    public InputActionReference usarKitAction;

    [Header("Munição")]
    public int municao = 30;                // balas que estão dentro da arma
    public int balasPorCarregador = 30;
    public int carregadores = 1;
    public int maxCarregadores = 3;

    [Header("Kits de vida")]
    public int kitsVida = 0;
    public int maxKitsVida = 3;
    public float curaPorKit = 25f;

    [Header("Cartão")]
    public bool temCartaoAcesso = false;

    private HUDJogador hud;
    private MensagensHUD mensagens;
    private VidaJogador vida;

    void Start()
    {
        // O HUD é um prefab, por isso é procurado em cada cena
        hud = FindAnyObjectByType<HUDJogador>();
        mensagens = FindAnyObjectByType<MensagensHUD>();
        vida = GetComponent<VidaJogador>();

        usarKitAction.action.performed += UsarKit;
        usarKitAction.action.Enable();

        AtualizarHUD();
    }

    void OnDestroy()
    {
        usarKitAction.action.performed -= UsarKit;
    }

    // ---------- MUNIÇÃO ----------

    public void GastarMunicao()
    {
        municao = municao - 1;
        AtualizarHUD();
    }

    // Troca o carregador da arma por um cheio. Devolve true se conseguiu recarregar.
    public bool Recarregar()
    {
        if (municao >= balasPorCarregador)
        {
            mensagens.MostrarMensagem("A arma já está carregada");
            return false;
        }

        if (carregadores <= 0)
        {
            mensagens.MostrarMensagem("Não tens carregadores");
            return false;
        }

        carregadores = carregadores - 1;
        municao = balasPorCarregador;
        AtualizarHUD();
        return true;
    }

    // Devolve true se o carregador coube no inventário
    public bool ApanharCarregador()
    {
        if (carregadores >= maxCarregadores)
        {
            mensagens.MostrarMensagem("Já tens o máximo de " + maxCarregadores + " carregadores");
            return false;
        }

        carregadores = carregadores + 1;
        AtualizarHUD();
        mensagens.MostrarMensagem("+1 carregador");
        return true;
    }

    // ---------- KITS DE VIDA ----------

    // Devolve true se o kit coube no inventário
    public bool ApanharKitVida()
    {
        if (kitsVida >= maxKitsVida)
        {
            mensagens.MostrarMensagem("Já tens o máximo de " + maxKitsVida + " kits de vida");
            return false;
        }

        kitsVida = kitsVida + 1;
        AtualizarHUD();
        mensagens.MostrarMensagem("+1 kit de vida (carrega em H para usar)");
        return true;
    }

    void UsarKit(InputAction.CallbackContext context)
    {
        if (kitsVida <= 0)
        {
            mensagens.MostrarMensagem("Não tens kits de vida");
            return;
        }

        if (vida.vidaAtual >= vida.vidaMaxima)
        {
            mensagens.MostrarMensagem("Já tens a vida cheia");
            return;
        }

        kitsVida = kitsVida - 1;
        vida.Curar(curaPorKit);
        AtualizarHUD();
        mensagens.MostrarMensagem("+" + curaPorKit + " vida");
    }

    // ---------- CARTÃO ----------

    public void ApanharCartao()
    {
        temCartaoAcesso = true;
        mensagens.MostrarCartao();
        mensagens.MostrarMensagem("Apanhaste o cartão de acesso");
    }

    // ---------- HUD ----------

    void AtualizarHUD()
    {
        hud.textoMunicao.text = "Munição: " + municao;
        mensagens.MostrarInventario(carregadores, maxCarregadores, kitsVida, maxKitsVida);
    }
}

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// Inventário do agente: munição, carregadores, kits de vida e cartão de acesso.
// Reinicia automaticamente ao entrar no "Exterior" (novo jogo) e transfere para o "Interior".
public class InventarioJogador : MonoBehaviour
{
    public InputActionReference usarKitAction;

    [Header("Munição")]
    public int municao = 30;
    public int balasPorCarregador = 30;
    public int carregadores = 1;
    public int maxCarregadores = 3;

    [Header("Kits de vida")]
    public int kitsVida = 0;
    public int maxKitsVida = 3;
    public float curaPorKit = 25f;

    [Header("Cartão")]
    public bool temCartaoAcesso = false;

    // Memória partilhada entre cenas (Exterior -> Interior)
    private static bool temDadosGuardados = false;
    private static int municaoGuardada;
    private static int carregadoresGuardados;
    private static int kitsVidaGuardados;
    private static bool cartaoGuardado;

    private HUDJogador hud;
    private MensagensHUD mensagens;
    private VidaJogador vida;

    void Awake()
    {
        string cenaAtual = SceneManager.GetActiveScene().name;

        // Sempre que comeca no Exterior (novo jogo), limpa os dados antigos
        if (cenaAtual == "Exterior")
        {
            temDadosGuardados = false;
        }

        if (temDadosGuardados)
        {
            municao = municaoGuardada;
            carregadores = carregadoresGuardados;
            kitsVida = kitsVidaGuardados;
            temCartaoAcesso = cartaoGuardado;
        }
        else
        {
            GuardarEstado();
        }
    }

    void Start()
    {
        hud = FindAnyObjectByType<HUDJogador>();
        mensagens = FindAnyObjectByType<MensagensHUD>();
        vida = GetComponent<VidaJogador>();

        if (usarKitAction != null)
        {
            usarKitAction.action.performed += UsarKit;
            usarKitAction.action.Enable();
        }

        AtualizarHUD();

        if (temCartaoAcesso && mensagens != null)
        {
            mensagens.MostrarCartao();
        }
    }

    void OnDestroy()
    {
        if (usarKitAction != null)
        {
            usarKitAction.action.performed -= UsarKit;
        }
    }

    void GuardarEstado()
    {
        temDadosGuardados = true;
        municaoGuardada = municao;
        carregadoresGuardados = carregadores;
        kitsVidaGuardados = kitsVida;
        cartaoGuardado = temCartaoAcesso;
    }

    public static void ReiniciarInventario()
    {
        temDadosGuardados = false;
    }

    // ---------- MUNIÇÃO ----------

    public void GastarMunicao()
    {
        municao = Mathf.Max(0, municao - 1);
        GuardarEstado();
        AtualizarHUD();
    }

    public bool Recarregar()
    {
        if (municao >= balasPorCarregador)
        {
            if (mensagens != null) mensagens.MostrarMensagem("A arma já está carregada");
            return false;
        }

        if (carregadores <= 0)
        {
            if (mensagens != null) mensagens.MostrarMensagem("Não tens carregadores");
            return false;
        }

        carregadores = carregadores - 1;
        municao = balasPorCarregador;
        GuardarEstado();
        AtualizarHUD();
        return true;
    }

    public bool ApanharCarregador()
    {
        if (carregadores >= maxCarregadores)
        {
            if (mensagens != null) mensagens.MostrarMensagem("Já tens o máximo de " + maxCarregadores + " carregadores");
            return false;
        }

        carregadores = carregadores + 1;
        GuardarEstado();
        AtualizarHUD();
        if (mensagens != null) mensagens.MostrarMensagem("+1 carregador");
        return true;
    }

    // ---------- KITS DE VIDA ----------

    public bool ApanharKitVida()
    {
        if (kitsVida >= maxKitsVida)
        {
            if (mensagens != null) mensagens.MostrarMensagem("Já tens o máximo de " + maxKitsVida + " kits de vida");
            return false;
        }

        kitsVida = kitsVida + 1;
        GuardarEstado();
        AtualizarHUD();
        if (mensagens != null) mensagens.MostrarMensagem("+1 kit de vida (carrega em H para usar)");
        return true;
    }

    void UsarKit(InputAction.CallbackContext context)
    {
        if (kitsVida <= 0)
        {
            if (mensagens != null) mensagens.MostrarMensagem("Não tens kits de vida");
            return;
        }

        if (vida != null && vida.vidaAtual >= vida.vidaMaxima)
        {
            if (mensagens != null) mensagens.MostrarMensagem("Já tens a vida cheia");
            return;
        }

        kitsVida = kitsVida - 1;
        if (vida != null) vida.Curar(curaPorKit);
        GuardarEstado();
        AtualizarHUD();
        if (mensagens != null) mensagens.MostrarMensagem("+" + curaPorKit + " vida");
    }

    // ---------- CARTÃO ----------

    public void ApanharCartao()
    {
        temCartaoAcesso = true;
        GuardarEstado();
        if (mensagens != null)
        {
            mensagens.MostrarCartao();
            mensagens.MostrarMensagem("Apanhaste o cartão de acesso");
        }
    }

    // ---------- HUD ----------

    public void AtualizarHUD()
    {
        if (hud != null && hud.textoMunicao != null)
            hud.textoMunicao.text = "Munição: " + municao;

        if (mensagens != null)
            mensagens.MostrarInventario(carregadores, maxCarregadores, kitsVida, maxKitsVida);
    }
}
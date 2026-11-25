using UnityEngine;

// Inventário simples do agente: munição e cartão de acesso.
// Vai no Jogador.
public class InventarioJogador : MonoBehaviour
{
    public int municao = 30;
    public bool temCartaoAcesso = false;

    private HUDJogador hud;
    private MensagensHUD mensagens;

    void Start()
    {
        // O HUD é um prefab, por isso é procurado em cada cena
        hud = FindAnyObjectByType<HUDJogador>();
        mensagens = FindAnyObjectByType<MensagensHUD>();
        AtualizarMunicaoHUD();
    }

    public void AdicionarMunicao(int quantidade)
    {
        municao = municao + quantidade;
        AtualizarMunicaoHUD();
        mensagens.MostrarMensagem("+" + quantidade + " munição");
    }

    public void ApanharCartao()
    {
        temCartaoAcesso = true;
        mensagens.MostrarCartao();
        mensagens.MostrarMensagem("Apanhaste o cartão de acesso");
    }

    void AtualizarMunicaoHUD()
    {
        hud.textoMunicao.text = "Munição: " + municao;
    }
}

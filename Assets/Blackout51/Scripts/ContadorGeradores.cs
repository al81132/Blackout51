using UnityEngine;

// Conta os geradores desligados e mostra a contagem no HUD ("Geradores desligados: 1/3").
// Ao desligar o último gerador, o jogo acaba com o painel de vitória.
// Vai num objeto vazio "ContadorGeradores" da cena Interior.
public class ContadorGeradores : MonoBehaviour
{
    public int totalGeradores = 3;
    public GameObject painelVitoria;
    public float atrasoVitoria = 2f;

    private int geradoresDesligados = 0;
    private MensagensHUD mensagens;

    void Start()
    {
        mensagens = FindAnyObjectByType<MensagensHUD>();
        mensagens.MostrarGeradores(geradoresDesligados, totalGeradores);
    }

    public void GeradorDesligado()
    {
        geradoresDesligados = geradoresDesligados + 1;
        mensagens.MostrarGeradores(geradoresDesligados, totalGeradores);

        if (geradoresDesligados == totalGeradores)
        {
            mensagens.MostrarMensagem("Todos os geradores estão desligados");

            // Pára a contagem da autodestruição
            Autodestruicao autodestruicao = FindAnyObjectByType<Autodestruicao>();
            if (autodestruicao != null)
            {
                autodestruicao.Parar();
            }

            Invoke("Vitoria", atrasoVitoria);
        }
        else
        {
            mensagens.MostrarMensagem("Gerador desligado");
        }
    }

    void Vitoria()
    {
        // Bloqueia o jogador (movimento, olhar e disparo)
        ControloJogador controlo = FindAnyObjectByType<ControloJogador>();
        if (controlo != null)
        {
            controlo.enabled = false;
        }

        painelVitoria.SetActive(true);
        AudioListener.pause = true;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
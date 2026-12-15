using UnityEngine;
using TMPro;

public class ContadorGeradores : MonoBehaviour
{
    public int totalGeradores = 3;
    public GameObject painelVitoria;
    public TextMeshProUGUI textoTempoFinal;
    public float atrasoVitoria = 2f;

    private int geradoresDesligados = 0;
    private MensagensHUD mensagens;

    void Start()
    {
        mensagens = FindAnyObjectByType<MensagensHUD>();
        if (mensagens != null)
            mensagens.MostrarGeradores(geradoresDesligados, totalGeradores);
    }

    public void GeradorDesligado()
    {
        geradoresDesligados = geradoresDesligados + 1;
        if (mensagens != null)
            mensagens.MostrarGeradores(geradoresDesligados, totalGeradores);

        if (geradoresDesligados == totalGeradores)
        {
            if (mensagens != null)
                mensagens.MostrarMensagem("Todos os geradores estão desligados");

            // Pára a contagem da autodestruição e o tempo total da partida
            Autodestruicao autodestruicao = FindAnyObjectByType<Autodestruicao>();
            if (autodestruicao != null)
            {
                autodestruicao.Parar();
            }

            TempoTotalJogo.Parar();

            Invoke("Vitoria", atrasoVitoria);
        }
        else
        {
            if (mensagens != null)
                mensagens.MostrarMensagem("Gerador desligado");
        }
    }

    void Vitoria()
    {
        ControloJogador controlo = FindAnyObjectByType<ControloJogador>();
        if (controlo != null)
        {
            controlo.enabled = false;
        }

        if (textoTempoFinal != null)
        {
            textoTempoFinal.text = "Tempo total da missão: " + TempoTotalJogo.FormatarTempo(TempoTotalJogo.tempoAcumulado);
        }

        if (painelVitoria != null)
            painelVitoria.SetActive(true);

        AudioListener.pause = true;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
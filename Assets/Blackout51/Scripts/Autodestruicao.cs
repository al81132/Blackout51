using UnityEngine;
using TMPro;

public class Autodestruicao : MonoBehaviour
{
    public float tempoTotal = 300f;
    public float penalizacaoMorte = 20f;
    public TextMeshProUGUI textoTempo;
    public AudioSource somBip;
    public Light[] luzesAviso;
    public VidaJogador vidaJogador;

    private float tempoRestante;
    private bool ativa = true;
    private int ultimoSegundo = -1;
    private MensagensHUD mensagens;

    void Start()
    {
        tempoRestante = tempoTotal;
        mensagens = FindAnyObjectByType<MensagensHUD>();
        foreach (Light luz in luzesAviso) { luz.enabled = false; }
    }

    void Update()
    {
        if (!ativa) { return; }

        tempoRestante -= Time.deltaTime;

        if (tempoRestante <= 0f)
        {
            tempoRestante = 0f;
            ativa = false;
            textoTempo.text = "AUTODESTRUIÇÃO 00:00";

            ControladorGameOver gameOver = FindAnyObjectByType<ControladorGameOver>();
            if (gameOver != null)
            {
                gameOver.MostrarGameOver("O tempo da autodestruição esgotou-se!");
            }
            return;
        }

        int minutos = Mathf.FloorToInt(tempoRestante / 60f);
        int segundos = Mathf.FloorToInt(tempoRestante % 60f);
        textoTempo.text = "AUTODESTRUIÇÃO " + minutos.ToString("00") + ":" + segundos.ToString("00");

        if (tempoRestante <= 60f)
        {
            textoTempo.color = Color.red;

            bool ligada = Mathf.PingPong(Time.time * 3f, 1f) > 0.5f;
            foreach (Light luz in luzesAviso) { luz.enabled = ligada; }

            int segundoAtual = Mathf.FloorToInt(tempoRestante);
            if (segundoAtual != ultimoSegundo)
            {
                ultimoSegundo = segundoAtual;
                somBip.Play();
            }
        }
    }

    public void PenalizarMorte()
    {
        tempoRestante -= penalizacaoMorte;
        mensagens.MostrarMensagem("Penalização: -" + penalizacaoMorte + " s");
    }

    public void Parar()
    {
        ativa = false;
    }
}
using UnityEngine;
using TMPro;

// Mensagens no ecrã (ex.: "Carrega em E para abrir o baú") e ícone do cartão de acesso.
// Vai no CanvasHUD.
public class MensagensHUD : MonoBehaviour
{
    public TMP_Text textoMensagem;
    public GameObject iconeCartao;
    public float duracaoMensagem = 3f;

    private float tempoRestante = 0f;

    void Start()
    {
        textoMensagem.text = "";
        iconeCartao.SetActive(false);
    }

    void Update()
    {
        // Apaga a mensagem passados alguns segundos
        if (tempoRestante > 0f)
        {
            tempoRestante = tempoRestante - Time.deltaTime;
            if (tempoRestante <= 0f)
            {
                textoMensagem.text = "";
            }
        }
    }

    public void MostrarMensagem(string texto)
    {
        textoMensagem.text = texto;
        tempoRestante = duracaoMensagem;
    }

    public void MostrarCartao()
    {
        iconeCartao.SetActive(true);
    }
}

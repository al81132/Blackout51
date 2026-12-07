using UnityEngine;
using TMPro;

// Mensagens no ecrã (ex.: "Carrega em E para abrir o baú"), ícone do cartão de acesso,
// texto do inventário (carregadores e kits de vida) e contagem dos geradores desligados.
// Vai no CanvasHUD.
public class MensagensHUD : MonoBehaviour
{
    public TMP_Text textoMensagem;
    public GameObject iconeCartao;
    public TMP_Text textoInventario;
    public TMP_Text textoGeradores;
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

    public void MostrarInventario(int carregadores, int maxCarregadores, int kits, int maxKits)
    {
        textoInventario.text = "Carregadores: " + carregadores + "/" + maxCarregadores + "   Kits de vida: " + kits + "/" + maxKits;
    }

    public void MostrarGeradores(int desligados, int total)
    {
        textoGeradores.text = "Geradores desligados: " + desligados + "/" + total;
    }
}

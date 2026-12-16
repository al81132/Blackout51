using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ControladorGameOver : MonoBehaviour
{
    [Header("Referências UI")]
    public GameObject painelGameOver;
    public TextMeshProUGUI textoMotivoGameOver;
    public string nomeCenaMenu = "MenuInicial";

    private ControloJogador controloJogador;
    private bool jogoTerminou = false;

    void Start()
    {
        controloJogador = FindAnyObjectByType<ControloJogador>();
        if (painelGameOver != null)
        {
            painelGameOver.SetActive(false);
        }
    }

    public void MostrarGameOver(string motivo = "O tempo da autodestruição esgotou-se!")
    {
        if (jogoTerminou) return;
        jogoTerminou = true;

        if (painelGameOver != null) painelGameOver.SetActive(true);
        if (textoMotivoGameOver != null) textoMotivoGameOver.text = motivo;
        if (controloJogador != null) controloJogador.enabled = false;

        // Pausa o jogo, liberta o rato e para o som do alarme
        AudioListener.pause = true;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void TentarNovamente()
    {
        AudioListener.pause = false;
        Time.timeScale = 1f;
        TempoTotalJogo.Reiniciar();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void VoltarMenuInicial()
    {
        AudioListener.pause = false;
        Time.timeScale = 1f;
        TempoTotalJogo.Reiniciar();
        SceneManager.LoadScene(nomeCenaMenu);
    }
}
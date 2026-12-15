using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class TempoTotalJogo : MonoBehaviour
{
    public static float tempoAcumulado = 0f;
    public static bool aContar = true;

    [Header("Opcional: mostrar tempo no HUD durante o jogo")]
    public TextMeshProUGUI textoTempoHUD;

    void Start()
    {
        // Se começou na cena Exterior, reinicia o cronómetro total da partida
        if (SceneManager.GetActiveScene().name == "Exterior")
        {
            tempoAcumulado = 0f;
            aContar = true;
        }
    }

    void Update()
    {
        if (!aContar) return;

        tempoAcumulado += Time.deltaTime;

        if (textoTempoHUD != null)
        {
            textoTempoHUD.text = "Tempo: " + FormatarTempo(tempoAcumulado);
        }
    }

    public static void Reiniciar()
    {
        tempoAcumulado = 0f;
        aContar = true;
    }

    public static void Parar()
    {
        aContar = false;
    }

    public static string FormatarTempo(float segundosTotais)
    {
        int minutos = Mathf.FloorToInt(segundosTotais / 60f);
        int segundos = Mathf.FloorToInt(segundosTotais % 60f);
        return minutos.ToString("00") + ":" + segundos.ToString("00");
    }
}
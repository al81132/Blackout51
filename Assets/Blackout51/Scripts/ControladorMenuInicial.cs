using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class ControladorMenuInicial : MonoBehaviour
{
    [Header("Painéis do Menu")]
    public GameObject painelPrincipal;
    public GameObject painelInstrucoes;
    public GameObject painelOpcoes;
    public GameObject painelCreditos;

    [Header("Opções (Volume)")]
    public Slider sliderVolume;
    public TextMeshProUGUI textoValorVolume;

    void Start()
    {
        // Garantir que o rato está solto e o tempo a correr normal
        Time.timeScale = 1f;
        AudioListener.pause = false;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        MostrarPainelPrincipal();

        // Carregar volume guardado (por defeito 100%)
        float volumeGuardado = PlayerPrefs.GetFloat("VolumeGeral", 1f);
        AudioListener.volume = volumeGuardado;
        if (sliderVolume != null)
        {
            sliderVolume.value = volumeGuardado;
            AtualizarTextoVolume(volumeGuardado);
        }
    }

    public void Jogar()
    {
        TempoTotalJogo.Reiniciar();
        SceneManager.LoadScene("Exterior");
    }

    public void MostrarPainelPrincipal()
    {
        if (painelPrincipal != null) painelPrincipal.SetActive(true);
        if (painelInstrucoes != null) painelInstrucoes.SetActive(false);
        if (painelOpcoes != null) painelOpcoes.SetActive(false);
        if (painelCreditos != null) painelCreditos.SetActive(false);
    }

    public void AbrirInstrucoes()
    {
        if (painelPrincipal != null) painelPrincipal.SetActive(false);
        if (painelInstrucoes != null) painelInstrucoes.SetActive(true);
    }

    public void AbrirOpcoes()
    {
        if (painelPrincipal != null) painelPrincipal.SetActive(false);
        if (painelOpcoes != null) painelOpcoes.SetActive(true);
    }

    public void AbrirCreditos()
    {
        if (painelPrincipal != null) painelPrincipal.SetActive(false);
        if (painelCreditos != null) painelCreditos.SetActive(true);
    }

    public void AlterarVolume(float valor)
    {
        AudioListener.volume = valor;
        PlayerPrefs.SetFloat("VolumeGeral", valor);
        AtualizarTextoVolume(valor);
    }

    private void AtualizarTextoVolume(float valor)
    {
        if (textoValorVolume != null)
            textoValorVolume.text = Mathf.RoundToInt(valor * 100f) + "%";
    }

    public void SairJogo()
    {
        Debug.Log("A sair do BLACKOUT 51...");
        Application.Quit();
    }
}
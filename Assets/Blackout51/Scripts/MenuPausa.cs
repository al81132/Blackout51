using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class MenuPausa : MonoBehaviour
{
    public GameObject painelPausa;
    public string nomeCenaMenu = "MenuInicial";

    private bool estaPausado = false;
    private ControloJogador controloJogador;

    void Start()
    {
        controloJogador = FindAnyObjectByType<ControloJogador>();
        if (painelPausa != null)
        {
            painelPausa.SetActive(false);
        }
    }

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (estaPausado)
                ContinuarJogo();
            else
                PausarJogo();
        }
    }

    public void PausarJogo()
    {
        // Não pausa se o jogo já tiver terminado (Vitória ou Game Over)
        if (Time.timeScale == 0f && !estaPausado) return;

        estaPausado = true;
        if (painelPausa != null) painelPausa.SetActive(true);
        if (controloJogador != null) controloJogador.enabled = false;

        AudioListener.pause = true;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ContinuarJogo()
    {
        estaPausado = false;
        if (painelPausa != null) painelPausa.SetActive(false);
        if (controloJogador != null) controloJogador.enabled = true;

        AudioListener.pause = false;
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void ReiniciarNivel()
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
using UnityEngine;

public class AlarmeGlobal : MonoBehaviour
{
    public Light[] luzes;
    public AudioSource sirene;
    public float velocidade = 4f;
    public float intensidadeMaxima = 3f;
    public bool ativo = false;

    private MensagensHUD mensagens;

    void Start()
    {
        mensagens = FindAnyObjectByType<MensagensHUD>();
        foreach (Light luz in luzes) { luz.enabled = false; }
    }

    public void Ativar()
    {
        if (ativo) { return; }
        ativo = true;
        sirene.Play();
        foreach (Light luz in luzes) { luz.enabled = true; }
        mensagens.MostrarMensagem("ALARME ATIVADO!");
    }

    void Update()
    {
        if (!ativo) { return; }
        float t = Mathf.PingPong(Time.time * velocidade, 1f);
        foreach (Light luz in luzes) { luz.intensity = t * intensidadeMaxima; }
    }
}
using UnityEngine;

// Vida de um inimigo (cacador ou torreta).
// Vai no objeto raiz do inimigo. A ArmaJogador procura este script no objeto atingido.
public class VidaInimigo : MonoBehaviour
{
    public float vidaMaxima = 100f;
    public float vidaAtual;
    public bool estaMorto;

    [Header("Ao morrer")]
    public GameObject largarAoMorrer;         // ex.: prefab de pick-up de municao (opcional)
    public float tempoAteDesaparecer = 15f;

    private RoboCacador cacador;
    private Torreta torreta;

    void Start()
    {
        vidaAtual = vidaMaxima;
        cacador = GetComponent<RoboCacador>();
        torreta = GetComponent<Torreta>();
    }

    public void ReceberDano(float dano)
    {
        if (estaMorto)
        {
            return;
        }

        vidaAtual -= dano;

        // Levar um tiro alerta o cacador ou a torreta
        if (cacador != null)
        {
            cacador.ReceberAlerta();
        }
        if (torreta != null)
        {
            torreta.ReceberAlerta();
        }

        if (vidaAtual <= 0f)
        {
            Morrer();
        }
    }

    void Morrer()
    {
        estaMorto = true;
        vidaAtual = 0f;

        if (cacador != null)
        {
            cacador.Morrer();
        }
        if (torreta != null)
        {
            torreta.Morrer();
        }

        if (largarAoMorrer != null)
        {
            Instantiate(largarAoMorrer, transform.position + Vector3.up * 0.5f, Quaternion.identity);
        }

        Destroy(gameObject, tempoAteDesaparecer);
    }
}
using UnityEngine;

// Vida de um inimigo (cacador ou, mais tarde, torreta).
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

    void Start()
    {
        vidaAtual = vidaMaxima;
        cacador = GetComponent<RoboCacador>();
    }

    public void ReceberDano(float dano)
    {
        if (estaMorto)
        {
            return;
        }

        vidaAtual -= dano;

        // Levar um tiro faz o cacador perseguir o jogador, mesmo que nao o tenha visto
        if (cacador != null)
        {
            cacador.ReceberAlerta();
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

        if (largarAoMorrer != null)
        {
            Instantiate(largarAoMorrer, transform.position + Vector3.up * 0.5f, Quaternion.identity);
        }

        Destroy(gameObject, tempoAteDesaparecer);
    }
}
using UnityEngine;
using UnityEngine.SceneManagement;

// Elevador ao fundo da casa da entrada do bunker.
// Quando o jogador entra na cabina: toca o som do elevador, as portas fecham
// (Animator do elevador, trigger "TriggerFecharPortas") e o ecrã escurece com a mensagem
// "A descer para o bunker..." (Animator do EcraTransicao, trigger "TriggerEscurecer").
// Depois de o ecrã ficar preto, muda para a cena "Interior" (como a escotilha do Tutorial 5).
// Precisa de um BoxCollider (Is Trigger) e de um Rigidbody (Is Kinematic).
public class ElevadorBunker : MonoBehaviour
{
    public Animator animElevador;
    public Animator animEcra;
    public AudioSource somElevador;

    private bool ativado = false;

    void OnTriggerEnter(Collider other)
    {
        if (other.name == "Jogador" && !ativado)
        {
            ativado = true;

            // O agente fica parado dentro do elevador
            other.GetComponent<ControloJogador>().enabled = false;

            somElevador.Play();
            animElevador.SetTrigger("TriggerFecharPortas");
            animEcra.SetTrigger("TriggerEscurecer");

            // Espera que o ecrã fique preto e muda de cena
            Invoke("MudarCena", 2.5f);
        }
    }

    void MudarCena()
    {
        SceneManager.LoadScene("Interior");
    }
}
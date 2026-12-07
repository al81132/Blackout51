using UnityEngine;

// Armadilha que tira vida ao jogador enquanto ele está dentro do collider (lasers).
// Precisa de um BoxCollider (Is Trigger) e de um Rigidbody (Is Kinematic).
// Opcional: um AudioSource com o som do choque.
// Usa OnTriggerStay: só faz dano enquanto o jogador está mesmo a tocar no laser.
// (Quando o jogador morre e volta ao checkpoint, o CharacterController é desligado e o Unity
//  não chama o OnTriggerExit; com o OnTriggerStay o dano pára logo, porque deixa de haver contacto.)
public class ArmadilhaDano : MonoBehaviour
{
    public float dano = 20f;
    public float intervaloDano = 1f;
    public string mensagemAviso = "Cuidado! Armadilha";

    private float tempoAteProximoDano = 0f;
    private AudioSource som;
    private MensagensHUD mensagens;

    void Start()
    {
        som = GetComponent<AudioSource>();
        mensagens = FindAnyObjectByType<MensagensHUD>();
    }

    void Update()
    {
        // Conta o tempo até poder voltar a fazer dano
        if (tempoAteProximoDano > 0f)
        {
            tempoAteProximoDano = tempoAteProximoDano - Time.deltaTime;
        }
    }

    void OnTriggerStay(Collider other)
    {
        if (other.name == "Jogador" && tempoAteProximoDano <= 0f)
        {
            VidaJogador vida = other.GetComponent<VidaJogador>();
            vida.ReceberDano(dano);
            tempoAteProximoDano = intervaloDano;
            mensagens.MostrarMensagem(mensagemAviso);

            if (som != null)
            {
                som.Play();
            }
        }
    }
}

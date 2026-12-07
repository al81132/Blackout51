using UnityEngine;

// Conta os geradores desligados e mostra a contagem no HUD ("Geradores desligados: 1/3").
// Vai num objeto vazio "ContadorGeradores" da cena Interior.
public class ContadorGeradores : MonoBehaviour
{
    public int totalGeradores = 3;

    private int geradoresDesligados = 0;
    private MensagensHUD mensagens;

    void Start()
    {
        mensagens = FindAnyObjectByType<MensagensHUD>();
        mensagens.MostrarGeradores(geradoresDesligados, totalGeradores);
    }

    public void GeradorDesligado()
    {
        geradoresDesligados = geradoresDesligados + 1;
        mensagens.MostrarGeradores(geradoresDesligados, totalGeradores);

        if (geradoresDesligados == totalGeradores)
        {
            mensagens.MostrarMensagem("Todos os geradores estão desligados");
        }
        else
        {
            mensagens.MostrarMensagem("Gerador desligado");
        }
    }
}

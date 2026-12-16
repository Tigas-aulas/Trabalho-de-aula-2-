using UnityEngine;

public class ZombieClick : MonoBehaviour
{
    public GameObject mensagem;

    public void MostrarMensagem()
    {
        mensagem.SetActive(true);  
    }

    public void Escondermensagem()
    {
        mensagem.SetActive(false);
    }
}

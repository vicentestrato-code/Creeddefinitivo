using UnityEngine;
using UnityEngine.SceneManagement;

public class botoesmenu : MonoBehaviour
{
    
    public void IniciarJogo()
    {
        SceneManager.LoadScene("Jogo");
        
    }
    public void VoltarAoMenu()
    {
        SceneManager.LoadScene("Menu");
    
    }
    public void SairDoJogo()
    {
        Application.Quit();
    }
}

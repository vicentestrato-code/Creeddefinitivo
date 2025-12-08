using UnityEngine;
using UnityEngine.SceneManagement;

public class botoesmenu : MonoBehaviour
{
    public string nomeDoFilho = "Configurações";
    public void IniciarJogo()
    {
        SceneManager.LoadScene("Jogo");
        
    }
    void Start()
    {
        FecharConfig();
    }

    public void VoltarAoMenu()
    {
        SceneManager.LoadScene("Menu");
    
    }
    public void MostrarConfig()
    {
        Transform filho = transform.Find(nomeDoFilho);
		filho.gameObject.SetActive(true);
    }
    public void FecharConfig()
    {
        Transform filho = transform.Find(nomeDoFilho);
		filho.gameObject.SetActive(false);
    }
}

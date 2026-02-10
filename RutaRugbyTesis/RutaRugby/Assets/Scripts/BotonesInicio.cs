using UnityEngine;
using UnityEngine.SceneManagement;

public class BotonesInicio : MonoBehaviour
{
    public void JuegoPrincipal()
    {
        SceneManager.LoadScene(1);
    }
    public void JuegoRitmo()
    {
        SceneManager.LoadScene(2);
    }
    public void JuegoRun()
    {
        SceneManager.LoadScene(3);
    }
    public void JuegoPreguntas()
    {
        SceneManager.LoadScene(4);
    }
    public void Puntaje()
    {
        SceneManager.LoadScene(5);
    }
    public void Coleccionables()
    {
        SceneManager.LoadScene(6);
    }
    public void Tienda()
    {
        SceneManager.LoadScene(7);
    }
}

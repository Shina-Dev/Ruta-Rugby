using UnityEngine;

public class PausePanel : MonoBehaviour
{

    public GameObject PaneldePausa;
    void Update()
    {
        
    }
    public void Pause()
    {
        PaneldePausa.SetActive(true);
        Time.timeScale = 0f;
    }
    public void Continuar()
    {
        PaneldePausa.SetActive(false);
        Time.timeScale = 1.0f;
    }
}

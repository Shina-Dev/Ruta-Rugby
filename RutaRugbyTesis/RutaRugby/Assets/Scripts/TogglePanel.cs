using UnityEngine;

public class TogglePanel : MonoBehaviour
{
    public GameObject[] imagenes; // las 3 imágenes
    public GameObject[] botones;  // los 3 botones
    private bool activo = false;  // para saber si están visibles

    public void Toggle()
    {
        activo = !activo; // alterna el estado

        foreach (GameObject img in imagenes)
            img.SetActive(activo);

        foreach (GameObject btn in botones)
            btn.SetActive(activo);
    }
}


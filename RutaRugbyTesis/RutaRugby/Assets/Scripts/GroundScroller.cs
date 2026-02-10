using UnityEngine;

public class GroundScroller : MonoBehaviour
{
    [Header("Configuración")]
    public float velocidadScroll = 5f;
    public float alturaTile = 10f; // Altura del sprite del suelo

    [Header("Referencias")]
    public Transform tile1; // Primer tile del suelo
    public Transform tile2; // Segundo tile del suelo

    private float posicionReinicio;

    void Start()
    {
        // Calcular la posición donde se reinicia el tile
        posicionReinicio = -alturaTile;
    }

    void Update()
    {
        // Mover ambos tiles hacia abajo
        tile1.position += Vector3.down * velocidadScroll * Time.deltaTime;
        tile2.position += Vector3.down * velocidadScroll * Time.deltaTime;

        // Si tile1 sale de la pantalla por abajo, reposicionarlo arriba
        if (tile1.position.y <= posicionReinicio)
        {
            Vector3 nuevaPos = tile1.position;
            nuevaPos.y = tile2.position.y + alturaTile;
            tile1.position = nuevaPos;
        }

        // Si tile2 sale de la pantalla por abajo, reposicionarlo arriba
        if (tile2.position.y <= posicionReinicio)
        {
            Vector3 nuevaPos = tile2.position;
            nuevaPos.y = tile1.position.y + alturaTile;
            tile2.position = nuevaPos;
        }
    }

    // Método para detener el scroll cuando termine el juego
    public void DetenerScroll()
    {
        velocidadScroll = 0f;
    }
}
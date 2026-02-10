using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float velocidad = 5f;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Leer input horizontal y vertical
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        // Crear vector de movimiento
        Vector2 movimiento = new Vector2(moveX, moveY).normalized;

        // Aplicar movimiento
        rb.linearVelocity = movimiento * velocidad;

        // Limitar a los bordes de la pantalla
        Vector3 posicion = transform.position;
        Vector3 esquinaInferior = Camera.main.ViewportToWorldPoint(new Vector3(0, 0, 0));
        Vector3 esquinaSuperior = Camera.main.ViewportToWorldPoint(new Vector3(1, 1, 0));

        posicion.x = Mathf.Clamp(posicion.x, esquinaInferior.x, esquinaSuperior.x);
        posicion.y = Mathf.Clamp(posicion.y, esquinaInferior.y, esquinaSuperior.y);

        transform.position = posicion;
    }
}
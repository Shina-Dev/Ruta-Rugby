using UnityEngine;
using TMPro;

public class RugbyRunner : MonoBehaviour
{
    [Header("Referencias del Jugador")]
    public Transform jugador;
    public float velocidadCambioCarril = 10f;

    [Header("Sistema de Carriles")]
    public float[] posicionesCarriles = new float[] { -2f, 0f, 2f }; // Izquierda, Centro, Derecha
    private int carrilActual = 1; // Empieza en el centro

    [Header("Sistema de Obstáculos")]
    public GameObject obstaculoPrefab;
    public Transform spawnerPosition; // Posición donde aparecen los obstáculos (arriba)
    public float distanciaEntreObstaculos = 10f;
    public float velocidadObstaculos = 5f;

    [Header("Sistema de Distancia")]
    public float distanciaInicial = 50f;
    private float distanciaRecorrida = 0f;

    [Header("UI")]
    public TextMeshProUGUI textoDistancia;
    public GameObject panelVictoria;
    public GameObject panelGameOver;
    public TextMeshProUGUI textoVictoria;
    public TextMeshProUGUI textoGameOver;

    private bool juegoActivo = true;
    private float distanciaParaSiguienteObstaculo = 0f;

    void Start()
    {
        // Ocultar paneles
        if (panelVictoria != null) panelVictoria.SetActive(false);
        if (panelGameOver != null) panelGameOver.SetActive(false);

        // Posicionar jugador en el carril central
        if (jugador != null)
        {
            Vector3 pos = jugador.position;
            pos.x = posicionesCarriles[carrilActual];
            jugador.position = pos;
        }

        ActualizarUI();
    }

    void Update()
    {
        if (!juegoActivo) return;

        // Control de cambio de carril
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            CambiarCarril(-1); // Mover a la izquierda
        }
        else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            CambiarCarril(1); // Mover a la derecha
        }

        // Mover jugador suavemente hacia el carril objetivo
        MoverJugadorHaciaCarril();

        // Simular avance (los obstáculos se mueven hacia el jugador)
        distanciaRecorrida += velocidadObstaculos * Time.deltaTime;
        ActualizarUI();

        // Verificar si llegó a la zona de anotación
        if (distanciaRecorrida >= distanciaInicial)
        {
            Victoria();
            return;
        }

        // Sistema de spawn de obstáculos
        distanciaParaSiguienteObstaculo -= velocidadObstaculos * Time.deltaTime;
        if (distanciaParaSiguienteObstaculo <= 0)
        {
            SpawnearObstaculo();
            distanciaParaSiguienteObstaculo = distanciaEntreObstaculos;
        }
    }

    void CambiarCarril(int direccion)
    {
        carrilActual += direccion;

        // Limitar entre 0 y 2 (los 3 carriles)
        carrilActual = Mathf.Clamp(carrilActual, 0, posicionesCarriles.Length - 1);
    }

    void MoverJugadorHaciaCarril()
    {
        if (jugador == null) return;

        Vector3 posicionObjetivo = jugador.position;
        posicionObjetivo.x = posicionesCarriles[carrilActual];

        jugador.position = Vector3.Lerp(jugador.position, posicionObjetivo, velocidadCambioCarril * Time.deltaTime);
    }

    void SpawnearObstaculo()
    {
        if (obstaculoPrefab == null || spawnerPosition == null) return;

        // Elegir un carril aleatorio
        int carrilAleatorio = Random.Range(0, posicionesCarriles.Length);

        // Crear obstáculo en la posición del spawner
        Vector3 posicionSpawn = spawnerPosition.position;
        posicionSpawn.x = posicionesCarriles[carrilAleatorio];

        GameObject obstaculo = Instantiate(obstaculoPrefab, posicionSpawn, Quaternion.identity);

        // Agregar componente para mover el obstáculo
        ObstaculoMover mover = obstaculo.AddComponent<ObstaculoMover>();
        mover.velocidad = velocidadObstaculos;
    }

    void ActualizarUI()
    {
        if (textoDistancia != null)
        {
            float metrosRestantes = distanciaInicial - distanciaRecorrida;
            metrosRestantes = Mathf.Max(0, metrosRestantes);
            textoDistancia.text = $"{Mathf.CeilToInt(metrosRestantes)}m";
        }
    }

    public void GameOver()
    {
        if (!juegoActivo) return; // Evitar llamadas múltiples

        juegoActivo = false;

        if (panelGameOver != null)
        {
            panelGameOver.SetActive(true);
            if (textoGameOver != null)
            {
                textoGameOver.text = "¡Perdiste!\n\nChocaste un obstáculo";
            }
        }

        Debug.Log("Game Over - Chocaste un obstáculo");

        // Volver al menú después de 1 segundo
        Invoke("VolverAlMenu", 1f);
    }

    void Victoria()
    {
        juegoActivo = false;

        if (panelVictoria != null)
        {
            panelVictoria.SetActive(true);
            if (textoVictoria != null)
            {
                textoVictoria.text = "¡Try anotado!\n\n¡Ganaste!";
            }
        }

        Debug.Log("¡Victoria! Llegaste a la zona de anotación");

        // Volver al menú después de 1 segundo
        Invoke("VolverAlMenu", 1f);
    }

    void VolverAlMenu()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(1);
    }
}

// Clase auxiliar para mover obstáculos hacia abajo
public class ObstaculoMover : MonoBehaviour
{
    public float velocidad = 5f;
    private RugbyRunner gameManager;

    void Start()
    {
        gameManager = FindObjectOfType<RugbyRunner>();
    }

    void Update()
    {
        // Mover obstáculo hacia abajo (hacia el jugador)
        transform.position += Vector3.down * velocidad * Time.deltaTime;

        // Destruir si sale de la pantalla
        if (transform.position.y < -10f)
        {
            Destroy(gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        // Si choca con el jugador
        if (collision.CompareTag("Player"))
        {
            if (gameManager != null)
            {
                gameManager.GameOver();
            }
            Destroy(gameObject);
        }
    }
}
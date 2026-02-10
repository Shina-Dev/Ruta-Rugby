using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class RhythmPassGame : MonoBehaviour
{
    [Header("Referencias de Jugadores")]
    public Transform jugador1; // Jugador izquierda
    public Transform jugador2; // Jugador derecha
    public Transform pelota;

    [Header("Sistema de Enemigos")]
    public Transform enemigoSpawnPoint; // Punto de spawn derecha
    public GameObject enemigoPrefab;
    public float velocidadEnemigo = 3f;
    public float tiempoEntreEnemigos = 4f; // Segundos entre cada spawn

    [Header("Sistema de Ritmo")]
    public RectTransform barraRitmo; // La barra completa
    public RectTransform flechaIndicador; // La flecha que se mueve
    public RectTransform zonaAcierto; // La zona verde donde hay que acertar
    public float velocidadFlecha = 200f;
    public float incrementoVelocidad = 50f; // Aumenta cada pase

    [Header("UI")]
    public TextMeshProUGUI textoPases;
    public TextMeshProUGUI textoTiempo;
    public TextMeshProUGUI textoGameOver;
    public TextMeshProUGUI textoVictoria;
    public GameObject panelGameOver;
    public GameObject panelVictoria;

    [Header("Configuración")]
    public float margenError = 30f; // Pixeles de margen para acertar
    public float tiempoTotal = 60f; // 1 minuto

    private bool pelotaEnJugador1 = true;
    private int pasesExitosos = 0;
    private bool juegoActivo = true;
    private float tiempoRestante;
    private float tiempoParaSiguienteEnemigo;
    private float direccionFlecha = -1f; // -1 = izquierda, 1 = derecha
    private List<Transform> enemigosActivos = new List<Transform>();

    void Start()
    {
        // Ocultar paneles
        if (panelGameOver != null) panelGameOver.SetActive(false);
        if (panelVictoria != null) panelVictoria.SetActive(false);

        // Iniciar timer
        tiempoRestante = tiempoTotal;
        tiempoParaSiguienteEnemigo = tiempoEntreEnemigos;

        ActualizarUI();
        SpawnearEnemigo(); // Primer enemigo
        PosicionarPelota();

        // Posicionar flecha al inicio (derecha de la barra)
        float anchoBarraMedia = barraRitmo.rect.width / 2f;
        flechaIndicador.anchoredPosition = new Vector2(anchoBarraMedia, flechaIndicador.anchoredPosition.y);
    }

    void Update()
    {
        if (!juegoActivo) return;

        // Actualizar timer
        tiempoRestante -= Time.deltaTime;
        ActualizarUI();

        // Verificar si se acabó el tiempo
        if (tiempoRestante <= 0)
        {
            Victoria();
            return;
        }

        // Sistema de spawn automático de enemigos
        tiempoParaSiguienteEnemigo -= Time.deltaTime;
        if (tiempoParaSiguienteEnemigo <= 0)
        {
            SpawnearEnemigo();
            tiempoParaSiguienteEnemigo = tiempoEntreEnemigos;
        }

        // Mover la flecha de lado a lado
        MoverFlecha();

        // Detectar input para pasar
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            IntentarPase();
        }

        // Mover todos los enemigos
        MoverEnemigos();
    }

    void MoverFlecha()
    {
        // La flecha se mueve de lado a lado como un péndulo
        float nuevaPosX = flechaIndicador.anchoredPosition.x + (velocidadFlecha * direccionFlecha * Time.deltaTime);

        // Obtener límites de la barra
        float anchoBarraMedia = barraRitmo.rect.width / 2f;

        // Si llega a los bordes, invertir la dirección
        if (nuevaPosX <= -anchoBarraMedia)
        {
            nuevaPosX = -anchoBarraMedia;
            direccionFlecha = 1f; // Cambiar a derecha
        }
        else if (nuevaPosX >= anchoBarraMedia)
        {
            nuevaPosX = anchoBarraMedia;
            direccionFlecha = -1f; // Cambiar a izquierda
        }

        flechaIndicador.anchoredPosition = new Vector2(nuevaPosX, flechaIndicador.anchoredPosition.y);
    }

    void IntentarPase()
    {
        // Verificar si la flecha está en la zona de acierto
        float posFlecha = flechaIndicador.anchoredPosition.x;
        float posZona = zonaAcierto.anchoredPosition.x;
        float anchoZona = zonaAcierto.rect.width / 2f;

        // Calcular si está dentro del rango
        if (posFlecha >= posZona - anchoZona - margenError &&
            posFlecha <= posZona + anchoZona + margenError)
        {
            // ¡Acierto!
            PaseExitoso();
        }
        else
        {
            // Falló el timing
            GameOver();
        }
    }

    void PaseExitoso()
    {
        pasesExitosos++;
        ActualizarUI();

        // Cambiar la pelota al otro jugador
        pelotaEnJugador1 = !pelotaEnJugador1;
        PosicionarPelota();

        // Aumentar velocidad - EL JUEGO SE VUELVE MÁS DIFÍCIL
        velocidadFlecha += incrementoVelocidad;
    }

    void SpawnearEnemigo()
    {
        if (enemigoPrefab != null && enemigoSpawnPoint != null)
        {
            Transform nuevoEnemigo = Instantiate(enemigoPrefab, enemigoSpawnPoint.position, Quaternion.identity).transform;
            enemigosActivos.Add(nuevoEnemigo);
        }
    }

    void MoverEnemigos()
    {
        // Mover todos los enemigos de derecha a izquierda
        for (int i = enemigosActivos.Count - 1; i >= 0; i--)
        {
            if (enemigosActivos[i] != null)
            {
                enemigosActivos[i].position += Vector3.left * velocidadEnemigo * Time.deltaTime;

                // Si sale de la pantalla, destruirlo
                if (enemigosActivos[i].position.x < -10f)
                {
                    Destroy(enemigosActivos[i].gameObject);
                    enemigosActivos.RemoveAt(i);
                }
            }
        }
    }

    void PosicionarPelota()
    {
        if (pelota != null)
        {
            if (pelotaEnJugador1)
            {
                pelota.position = jugador1.position + Vector3.up * 0.5f;
            }
            else
            {
                pelota.position = jugador2.position + Vector3.up * 0.5f;
            }
        }
    }

    void ActualizarUI()
    {
        if (textoPases != null)
        {
            textoPases.text = $"Pases: {pasesExitosos}";
        }

        if (textoTiempo != null)
        {
            int segundos = Mathf.CeilToInt(tiempoRestante);
            textoTiempo.text = $"Tiempo: {segundos}s";
        }
    }

    void GameOver()
    {
        juegoActivo = false;
        if (panelGameOver != null)
        {
            panelGameOver.SetActive(true);

            // Mostrar resultado en el panel
            if (textoGameOver != null)
            {
                textoGameOver.text = $"¡Perdiste!\n\nPases conseguidos: {pasesExitosos}";
            }
        }
        Debug.Log($"¡Perdiste! Conseguiste {pasesExitosos} pases");

        // Volver a la escena de índice 1 después de 1 segundo
        Invoke("VolverAlMenu", 1f);
    }

    void Victoria()
    {
        juegoActivo = false;
        if (panelVictoria != null)
        {
            panelVictoria.SetActive(true);

            // Mostrar resultado final
            if (textoVictoria != null)
            {
                textoVictoria.text = $"¡Tiempo completado!\n\nTotal de pases: {pasesExitosos}";
            }
        }
        Debug.Log($"¡Tiempo completado! Conseguiste {pasesExitosos} pases");

        // Volver a la escena de índice 1 después de 1 segundo
        Invoke("VolverAlMenu", 1f);
    }

    void VolverAlMenu()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(1);
    }

    public void ReiniciarJuego()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
        );
    }
}
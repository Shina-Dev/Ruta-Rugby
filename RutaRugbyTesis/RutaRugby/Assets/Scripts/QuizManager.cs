using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Linq;

public class QuizManager : MonoBehaviour
{
    [System.Serializable]
    public class Pregunta
    {
        public string textoPregunta;
        public string respuestaCorrecta;
        public string[] respuestasIncorrectas;
    }

    [Header("Referencias UI")]
    public TextMeshProUGUI textoPregunta;
    public Button[] botonesRespuesta; // Array de 3 botones
    public TextMeshProUGUI[] textosBoton; // Textos de los 3 botones
    public TextMeshProUGUI textoProgreso; // Cambiado de textoTerminado a textoProgreso

    [Header("Configuración")]
    public TextAsset archivoPreguntas; // Arrastra aquí el archivo .txt

    private List<Pregunta> todasLasPreguntas = new List<Pregunta>();
    private List<Pregunta> preguntasRestantes;
    private Pregunta preguntaActual;
    private int preguntasRespondidas = 0;
    private const int TOTAL_PREGUNTAS = 5;

    void Start()
    {
        // Cargar preguntas del archivo
        CargarPreguntasDesdeArchivo();

        // Mostrar progreso inicial
        if (textoProgreso != null)
        {
            textoProgreso.gameObject.SetActive(true);
            textoProgreso.text = "1/5";
        }

        // Configurar botones
        for (int i = 0; i < botonesRespuesta.Length; i++)
        {
            int index = i; // Capturar el índice para el closure
            botonesRespuesta[i].onClick.AddListener(() => VerificarRespuesta(index));
        }

        // Iniciar juego
        IniciarJuego();
    }

    void CargarPreguntasDesdeArchivo()
    {
        if (archivoPreguntas == null)
        {
            Debug.LogError("No se ha asignado el archivo de preguntas!");
            return;
        }

        // Leer el archivo línea por línea
        string[] lineas = archivoPreguntas.text.Split('\n');

        foreach (string linea in lineas)
        {
            // Ignorar líneas vacías
            if (string.IsNullOrWhiteSpace(linea))
                continue;

            // Separar por el delimitador |
            string[] partes = linea.Split('|');

            if (partes.Length == 4)
            {
                Pregunta nuevaPregunta = new Pregunta
                {
                    textoPregunta = partes[0].Trim(),
                    respuestaCorrecta = partes[1].Trim(),
                    respuestasIncorrectas = new string[]
                    {
                        partes[2].Trim(),
                        partes[3].Trim()
                    }
                };

                todasLasPreguntas.Add(nuevaPregunta);
            }
        }

        Debug.Log($"Se cargaron {todasLasPreguntas.Count} preguntas");
    }

    void IniciarJuego()
    {
        preguntasRespondidas = 0;
        preguntasRestantes = new List<Pregunta>(todasLasPreguntas);
        MostrarSiguientePregunta();
    }

    void MostrarSiguientePregunta()
    {
        if (preguntasRespondidas >= TOTAL_PREGUNTAS)
        {
            MostrarPanelTerminado();
            return;
        }

        // Actualizar texto de progreso
        if (textoProgreso != null)
        {
            textoProgreso.text = $"{preguntasRespondidas + 1}/{TOTAL_PREGUNTAS}";
        }

        // Seleccionar pregunta aleatoria
        int indexAleatorio = Random.Range(0, preguntasRestantes.Count);
        preguntaActual = preguntasRestantes[indexAleatorio];
        preguntasRestantes.RemoveAt(indexAleatorio);

        // Mostrar texto de pregunta
        textoPregunta.text = preguntaActual.textoPregunta;

        // Crear lista con todas las respuestas
        List<string> todasRespuestas = new List<string>();
        todasRespuestas.Add(preguntaActual.respuestaCorrecta);
        todasRespuestas.AddRange(preguntaActual.respuestasIncorrectas);

        // MEZCLAR RESPUESTAS ALEATORIAMENTE - esto hace que la correcta cambie de posición
        todasRespuestas = todasRespuestas.OrderBy(x => Random.value).ToList();

        // Asignar respuestas a los botones
        for (int i = 0; i < botonesRespuesta.Length; i++)
        {
            textosBoton[i].text = todasRespuestas[i];
            botonesRespuesta[i].interactable = true;

            // Resetear el color del botón a blanco
            Image imagenBoton = botonesRespuesta[i].GetComponent<Image>();
            if (imagenBoton != null)
            {
                imagenBoton.color = Color.white;
            }
        }
    }

    void VerificarRespuesta(int indexBoton)
    {
        string respuestaSeleccionada = textosBoton[indexBoton].text;

        // Verificar si la respuesta seleccionada es la correcta
        // No importa en qué botón esté, se compara el texto
        if (respuestaSeleccionada == preguntaActual.respuestaCorrecta)
        {
            Debug.Log("¡Respuesta correcta!");
            // Cambiar color del botón a verde directamente en el Image
            Image imagenBoton = botonesRespuesta[indexBoton].GetComponent<Image>();
            if (imagenBoton != null)
            {
                imagenBoton.color = Color.green;
            }
        }
        else
        {
            Debug.Log("Respuesta incorrecta. La correcta era: " + preguntaActual.respuestaCorrecta);
            // Cambiar color del botón a rojo directamente en el Image
            Image imagenBoton = botonesRespuesta[indexBoton].GetComponent<Image>();
            if (imagenBoton != null)
            {
                imagenBoton.color = Color.red;
            }
        }

        preguntasRespondidas++;

        // Desactivar botones temporalmente
        foreach (Button btn in botonesRespuesta)
        {
            btn.interactable = false;
        }

        // Esperar un momento antes de mostrar la siguiente pregunta
        Invoke("MostrarSiguientePregunta", 1f);
    }

    void MostrarPanelTerminado()
    {
        // Ocultar pregunta y botones
        textoPregunta.gameObject.SetActive(false);
        foreach (Button btn in botonesRespuesta)
        {
            btn.gameObject.SetActive(false);
        }

        // Mostrar texto "Terminaste"
        if (textoProgreso != null)
        {
            textoProgreso.text = "Terminaste";
        }

        // Volver a la escena de índice 1 después de 1 segundo
        Invoke("VolverAlMenu", 1f);
    }

    void VolverAlMenu()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(1);
    }

    // Método para reiniciar el juego (opcional)
    public void ReiniciarJuego()
    {
        if (textoProgreso != null)
        {
            textoProgreso.gameObject.SetActive(true);
            textoProgreso.text = "1/5";
        }

        textoPregunta.gameObject.SetActive(true);
        foreach (Button btn in botonesRespuesta)
        {
            btn.gameObject.SetActive(true);
        }

        IniciarJuego();
    }
}
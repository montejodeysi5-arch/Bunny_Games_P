using UnityEngine;

// Clase que controla el efecto de movimiento del título
public class EfectoTitulo : MonoBehaviour
{
    // Configuración del movimiento del título
    [Header("Configuracion del Movimiento")]

    // Controla la velocidad con la que se mueve el título
    [SerializeField] float velocidad = 2f;

    // Controla la altura o amplitud del movimiento
    [SerializeField] float altura = 10f;

    // Variable que almacena la posición inicial del título
    private Vector3 posicionInicial;

    // Variable que almacena la escala inicial del título
    private Vector3 escalaInicial;

    // Awake se ejecuta una sola vez al iniciar el objeto,
    // antes de que comience el funcionamiento del juego
    void Awake()
    {
        // Guardamos la posición exacta que tiene el título en la escena
        posicionInicial = transform.position;

        // Guardamos la escala original del título
        escalaInicial = transform.localScale;
    }

    // Update se ejecuta continuamente en cada fotograma del juego
    void Update()
    {
        // Calculamos una nueva posición en el eje Y utilizando Mathf.Sin
        // para generar un movimiento suave de arriba hacia abajo
        float nuevoY = posicionInicial.y + Mathf.Sin(Time.time * velocidad) * altura;

        // Actualizamos la posición del título manteniendo sus coordenadas X y Z
        transform.position = new Vector3(posicionInicial.x, nuevoY, posicionInicial.z);
    }
}
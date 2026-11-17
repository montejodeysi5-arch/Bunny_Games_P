using UnityEngine;

public class EfectoTitulo : MonoBehaviour
{
    [Header("Configuración del Movimiento")]
    [SerializeField] float velocidad = 2f;
    [SerializeField] float altura = 10f;

    private Vector3 posicionInicial;
    private Vector3 escalaInicial;

    // Awake se ejecuta una sola vez al iniciar, antes que todo
    void Awake()
    {
        // Guardamos la posición y escala EXACTA que tiene el título en la escena
        posicionInicial = transform.position;
        escalaInicial = transform.localScale;
    }

    void Update()
    {
        // Movimiento de flotación
        float nuevoY = posicionInicial.y + Mathf.Sin(Time.time * velocidad) * altura;
        transform.position = new Vector3(posicionInicial.x, nuevoY, posicionInicial.z);
    }
}
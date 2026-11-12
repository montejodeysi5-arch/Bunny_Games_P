using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class PlayerController : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] float velocidadCaminar = 5f;
    [SerializeField] float velocidadCorrer = 8f;
    [SerializeField] float fuerzaSalto = 12f;
    [SerializeField] Transform pies;
    [SerializeField] LayerMask capaSuelo;
    [SerializeField] SpriteRenderer visual;

    [Header("Sistema de Vidas")]
    [SerializeField] int vidasMaximas = 3;
    private int vidasActuales;
    [SerializeField] Transform puntoInicio;
    [SerializeField] float alturaMuerte = -10f;

    [Header("Interfaz de Usuario (UI)")]
    [SerializeField] Image[] corazones;
    [SerializeField] GameObject textoGameOver;

    Rigidbody2D cuerpo;
    InputAction mover, correr, saltar;
    float entradaX;
    bool quiereSaltar;

    void Awake()
    {
        cuerpo = GetComponent<Rigidbody2D>();
        mover = InputSystem.actions.FindAction("Move");
        correr = InputSystem.actions.FindAction("Sprint");
        saltar = InputSystem.actions.FindAction("Jump");

        // Aseguramos que el juego empiece sin pausas
        Time.timeScale = 1f;
        vidasActuales = vidasMaximas;
    }

    void Update()
    {
        // Si el juego está pausado (Game Over), no dejamos que el jugador se mueva
        if (Time.timeScale == 0f) return;

        entradaX = mover.ReadValue<Vector2>().x;
        if (saltar.WasPressedThisFrame()) quiereSaltar = true;

        if (visual != null)
        {
            if (entradaX > 0.01f) visual.flipX = false;
            else if (entradaX < -0.01f) visual.flipX = true;
        }

        // DETECTAR CAÍDA
        if (transform.position.y < alturaMuerte)
        {
            RecibirDano();
        }
    }

    void FixedUpdate()
    {
        // Si está pausado, no aplicamos física
        if (Time.timeScale == 0f) return;

        float vel = correr.IsPressed() ? velocidadCorrer : velocidadCaminar;
        Vector2 v = cuerpo.linearVelocity;
        v.x = entradaX * vel;

        bool enSuelo = Physics2D.OverlapCircle(pies.position, 0.1f, capaSuelo);

        if (quiereSaltar && enSuelo)
        {
            v.y = fuerzaSalto;
        }

        cuerpo.linearVelocity = v;
        quiereSaltar = false;
    }

    public void RecibirDano()
    {
        vidasActuales--;
        Debug.Log("¡Te caíste! Vidas restantes: " + vidasActuales);

        // Apagar el corazón correspondiente
        if (vidasActuales >= 0 && vidasActuales < corazones.Length)
        {
            corazones[vidasActuales].gameObject.SetActive(false);
        }

        if (vidasActuales <= 0)
        {
            // Mostrar Game Over y pausar el juego
            if (textoGameOver != null) textoGameOver.SetActive(true);

            cuerpo.linearVelocity = Vector2.zero; // Frenar al conejo
            Time.timeScale = 0f; // Pausa el tiempo (el juego se detiene)
        }
        else
        {
            // Volver al inicio
            transform.position = puntoInicio.position;
            cuerpo.linearVelocity = Vector2.zero;
        }
    }

    // Esta función es la que llamará tu botón cuando le den clic
    public void ReiniciarNivel()
    {
        Time.timeScale = 1f; // Quitamos la pausa antes de recargar la escena
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
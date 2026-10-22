using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float velocidadCaminar = 5f;
    [SerializeField] float velocidadCorrer = 8f;
    [SerializeField] float fuerzaSalto = 12f;
    [SerializeField] Transform pies;
    [SerializeField] LayerMask capaSuelo;

    [SerializeField] SpriteRenderer visual;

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
    }

    void Update()
    {
        entradaX = mover.ReadValue<Vector2>().x;
        if (saltar.WasPressedThisFrame()) quiereSaltar = true;
        if (visual != null)
        {
            if (entradaX > 0.01f) visual.flipX = false;
            else if (entradaX < -0.01f) visual.flipX = true;
        }
    }

    void FixedUpdate()
    {
        float vel = correr.IsPressed() ? velocidadCorrer : velocidadCaminar;
        Vector2 v = cuerpo.linearVelocity;
        v.x = entradaX * vel;

        bool enSuelo = Physics2D.OverlapCircle(
            pies.position, 0.1f, capaSuelo);

        if (quiereSaltar && enSuelo)
            {
                v.y = fuerzaSalto;
                if (AudioManager.Instancia != null) AudioManager.Instancia.Salto();
            }

        cuerpo.linearVelocity = v;
        quiereSaltar = false;
    }
}
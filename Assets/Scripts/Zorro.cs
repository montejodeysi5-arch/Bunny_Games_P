using UnityEngine;

public class Zorro : MonoBehaviour
{
    [Header("Movimiento")]
    [SerializeField] float velocidadPatrulla = 2.5f;
    [SerializeField] float velocidadPersecucion = 5.5f;
    [SerializeField] float distanciaPatrulla = 6f;

    [Header("Deteccion")]
    [SerializeField] float rangoDeteccion = 12f;
    [SerializeField] float rangoPerdida = 16f;

    [Header("Salto")]
    [SerializeField] float fuerzaSalto = 13f;
    [SerializeField] float velocidadEnSalto = 6f;
    [SerializeField] float distanciaSensor = 1.2f;
    [SerializeField] LayerMask capaSuelo;

    [Header("Dano")]
    [SerializeField] int dano = 1;

    [Header("Depuracion")]
    [SerializeField] bool depurar = true;

    Rigidbody2D cuerpo;
    Collider2D col;
    SpriteRenderer sprite;
    Transform jugador;
    Vector3 posInicial;
    float xInicial;
    int direccion = 1;
    bool persiguiendo;

    void Awake()
    {
        cuerpo = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
        sprite = GetComponent<SpriteRenderer>();
        posInicial = transform.position;
        xInicial = transform.position.x;
    }

    void Start()
    {
        jugador = GameObject.FindWithTag("Player").transform;
        if (capaSuelo.value == 0)
            Debug.LogWarning("Zorro: Capa Suelo esta en Nothing. Elige Ground.");
    }

    void FixedUpdate()
    {
        if (transform.position.y < -10f)
        {
            cuerpo.position = posInicial;
            cuerpo.linearVelocity = Vector2.zero;
            return;
        }

        float distancia = Vector2.Distance(transform.position, jugador.position);
        if (distancia <= rangoDeteccion) persiguiendo = true;
        else if (distancia > rangoPerdida) persiguiendo = false;

        Bounds b = col.bounds;

        Vector2 origenPies = new Vector2(b.center.x, b.min.y + 0.05f);
        bool enSuelo = Physics2D.Raycast(origenPies, Vector2.down, 0.3f, capaSuelo);

        if (persiguiendo)
        {
            float dx = jugador.position.x - transform.position.x;
            if (Mathf.Abs(dx) > 0.2f) direccion = dx > 0 ? 1 : -1;
        }

        Vector2 origenHoyo = new Vector2(
            b.center.x + direccion * (b.extents.x + distanciaSensor),
            b.min.y + 0.05f);
        bool sueloAdelante = Physics2D.Raycast(origenHoyo, Vector2.down, 1.0f, capaSuelo);
        bool hoyoAdelante = enSuelo && !sueloAdelante;

        Vector2 origenMuro = new Vector2(b.center.x, b.min.y + 0.3f);
        Vector2 dirMuro = Vector2.right * direccion;
        float largoMuro = b.extents.x + 0.5f;
        bool muroAdelante = Physics2D.Raycast(origenMuro, dirMuro, largoMuro, capaSuelo);

        if (depurar)
        {
            Debug.DrawRay(origenPies, Vector2.down * 0.3f, enSuelo ? Color.green : Color.red);
            Debug.DrawRay(origenHoyo, Vector2.down * 1.0f, sueloAdelante ? Color.green : Color.red);
            Debug.DrawRay(origenMuro, dirMuro * largoMuro, muroAdelante ? Color.red : Color.green);
        }

        bool jugadorAbajo = jugador.position.y < transform.position.y - 1.5f;

        float vx;
        float vy = cuerpo.linearVelocity.y;

        if (persiguiendo)
        {
            vx = direccion * velocidadPersecucion;

            if (enSuelo && muroAdelante)
            {
                vy = fuerzaSalto;
                if (depurar) Debug.Log("Zorro: salta obstaculo");
            }
            else if (enSuelo && hoyoAdelante)
            {
                if (jugadorAbajo) vx = 0f;
                else
                {
                    vy = fuerzaSalto;
                    if (depurar) Debug.Log("Zorro: salta hoyo");
                }
            }

            if (!enSuelo)
                vx = direccion * Mathf.Max(velocidadPersecucion, velocidadEnSalto);
        }
        else
        {
            if (transform.position.x > xInicial + distanciaPatrulla) direccion = -1;
            else if (transform.position.x < xInicial - distanciaPatrulla) direccion = 1;
            if (hoyoAdelante || muroAdelante) direccion = -direccion;
            vx = direccion * velocidadPatrulla;
        }
        sprite.flipX = direccion < 0;
        cuerpo.linearVelocity = new Vector2(vx, vy);
    }

    void OnCollisionStay2D(Collision2D otro)
    {
        if (otro.gameObject.CompareTag("Player"))
            GameManager.Instancia.PerderVida(dano);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, rangoDeteccion);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, rangoPerdida);
    }
}
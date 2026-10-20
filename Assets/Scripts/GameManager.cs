using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instancia;

    [SerializeField] int vidasMax = 3;
    [SerializeField] int zanahoriasMeta = 10;
    [SerializeField] float tiempoInvulnerable = 1.5f;

    public int Vidas { get; private set; }
    public int Zanahorias { get; private set; }
    public int ZanahoriasMeta => zanahoriasMeta;
    public bool EsInvulnerable => Time.time < finInvulnerable;

    float finInvulnerable;

    void Awake()
    {
        Instancia = this;
        Vidas = vidasMax;
        Zanahorias = 0;
    }

    public void SumarZanahoria()
    {
        Zanahorias++;
        Debug.Log($"Zanahorias: {Zanahorias}/{zanahoriasMeta}");
    }

    public void SumarVida()
    {
        if (Vidas < vidasMax) Vidas++;
        Debug.Log($"Vidas: {Vidas}/{vidasMax}");
    }

    public void PerderVida(int cantidad = 1)
    {
        if (EsInvulnerable || Vidas <= 0) return;
        Vidas = Mathf.Max(0, Vidas - cantidad);
        finInvulnerable = Time.time + tiempoInvulnerable;
        Debug.Log($"Vidas: {Vidas}/{vidasMax}");
        if (Vidas <= 0) Debug.Log("GAME OVER");
    }
}
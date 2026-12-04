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
    public bool NivelCompleto { get; private set; }
    public bool EsInvulnerable => Time.time < finInvulnerable;

    float finInvulnerable;

    void Awake()
    {
        // Inicializamos los valores del juego al comenzar el nivel.
        Instancia = this;
        Time.timeScale = 1f;
        Vidas = vidasMax;
        Zanahorias = 0;
        NivelCompleto = false;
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
        if (EsInvulnerable || Vidas <= 0 || NivelCompleto) return;
        Vidas = Mathf.Max(0, Vidas - cantidad);
        finInvulnerable = Time.time + tiempoInvulnerable;
        Debug.Log($"Vidas: {Vidas}/{vidasMax}");
        if (AudioManager.Instancia != null)
        {
            if (Vidas <= 0) AudioManager.Instancia.GameOver();
            else AudioManager.Instancia.Dano();
        }
        if (Vidas <= 0) Debug.Log("GAME OVER");
    }

    public void CompletarNivel()
    {
        if (NivelCompleto || Vidas <= 0) return;
        NivelCompleto = true;
        if (AudioManager.Instancia != null) AudioManager.Instancia.Victoria();
        Debug.Log($"NIVEL COMPLETADO | Zanahorias {Zanahorias}/{zanahoriasMeta} | Vidas {Vidas}");
    }
}
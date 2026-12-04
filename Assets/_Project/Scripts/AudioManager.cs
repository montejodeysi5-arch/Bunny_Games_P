using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instancia;

    [Header("Música de Fondo")]
    [SerializeField] AudioSource fuenteMusica;
    [SerializeField] AudioClip musicaMenu;
    [SerializeField] AudioClip musicaHuerto;
    [SerializeField] AudioClip musicaCueva;
    [SerializeField] AudioClip musicaBosque; // NUEVA: Música del Nivel 3

    [Header("Efectos de Sonido")]
    [SerializeField] AudioSource fuenteEfectos;
    [SerializeField] AudioClip salto;
    [SerializeField] AudioClip zanahoria;
    [SerializeField] AudioClip dorada;
    [SerializeField] AudioClip dano;
    [SerializeField] AudioClip victoria;
    [SerializeField] AudioClip gameOver;

    void Awake()
    {
        if (Instancia != null)
        {
            Destroy(gameObject);
            return;
        }

        Instancia = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        SceneManager.sceneLoaded += AlCargarEscena;
        
        // Forzamos la carga de la música del menú al iniciar
        AlCargarEscena(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        if (fuenteMusica == null) return;

        AudioClip clipACargar = null;

        // Dependiendo de la escena, elegimos la música
        if (escena.name == "00_MainMenu") clipACargar = musicaMenu;
        else if (escena.name == "Pieza1_Montejo") clipACargar = musicaHuerto;
        else if (escena.name == "Pieza2_Montejo") clipACargar = musicaCueva;
        else if (escena.name == "Pieza3_Montejo") clipACargar = musicaBosque; // NUEVA: Nivel 3

        if (clipACargar != null && fuenteMusica.clip != clipACargar)
        {
            fuenteMusica.clip = clipACargar;
            fuenteMusica.Play();
        }
    }

    // --- EFECTOS DE SONIDO ---
    public void Salto()      { Tocar(salto); }
    public void Zanahoria()  { Tocar(zanahoria); }
    public void Dorada()     { Tocar(dorada); }
    public void Dano()       { Tocar(dano); }
    public void Victoria()   { Tocar(victoria); }
    public void GameOver()   { Tocar(gameOver); }

    void Tocar(AudioClip clip)
    {
        if (clip != null && fuenteEfectos != null)
            fuenteEfectos.PlayOneShot(clip);
    }
}
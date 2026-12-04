using UnityEngine;
using UnityEngine.SceneManagement;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instancia;

    [Header("Fuente de Audio")]
    [SerializeField] AudioSource fuenteMusica;

    [Header("Clips de Música")]
    [SerializeField] AudioClip musicaMenu;
    [SerializeField] AudioClip musicaHuerto;
    [SerializeField] AudioClip musicaCueva;

    void Awake()
    {
        // Si ya existe un MusicManager, lo destruimos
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
        // Nos suscribimos al evento de cambio de escena
        SceneManager.sceneLoaded += AlCargarEscena;
    }

    void AlCargarEscena(Scene escena, LoadSceneMode modo)
    {
        AudioClip clipACargar = null;

        // Dependiendo de la escena, elegimos la música
        if (escena.name == "00_MainMenu")
        {
            clipACargar = musicaMenu;
        }
        else if (escena.name == "Pieza1_Montejo")
        {
            clipACargar = musicaHuerto;
        }
        else if (escena.name == "Pieza2_Montejo")
        {
            clipACargar = musicaCueva;
        }
        // Puedes agregar más niveles aquí

        // Si encontramos un clip, lo reproducimos
        if (clipACargar != null)
        {
            if (fuenteMusica.clip != clipACargar) // Para no reiniciar la música si es la misma
            {
                fuenteMusica.clip = clipACargar;
                fuenteMusica.Play();
            }
        }
    }
}
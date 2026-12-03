using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instancia;

    void Awake()
    {
        // Si ya existe un MusicManager, lo destruimos
        if (Instancia != null)
        {
            Destroy(gameObject);
            return;
        }

        Instancia = this;
        // ¡ELIMINAMOS DontDestroyOnLoad! 
        // Así, al cambiar de escena, este MusicManager se destruye y la música del menú se detiene.
    }
}
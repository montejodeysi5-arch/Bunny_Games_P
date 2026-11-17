using UnityEngine;

public class MusicManager : MonoBehaviour
{
    // Esta variable estática permite que cualquier otro script acceda a él si es necesario
    public static MusicManager Instancia;

    void Awake()
    {
        // Si ya existe un MusicManager en la escena, destruimos este nuevo para no tener dos canciones sonando a la vez
        if (Instancia != null)
        {
            Destroy(gameObject);
            return;
        }

        // Si no existe, este será el MusicManager oficial
        Instancia = this;

        // ¡EL TRUCO MÁGICO! Hace que este objeto no se destruya al cambiar de escena
        DontDestroyOnLoad(gameObject);
    }
}
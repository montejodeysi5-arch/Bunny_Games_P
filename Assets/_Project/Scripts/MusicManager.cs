using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager Instancia;

    void Awake()
    {
        if (Instancia != null)
        {
            Destroy(gameObject);
            return;
        }

        Instancia = this;
    }
}
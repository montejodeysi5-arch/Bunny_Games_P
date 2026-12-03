using UnityEngine;

public enum TipoZanahoria { Normal, Dorada }

public class Zanahoria : MonoBehaviour
{
    [SerializeField] TipoZanahoria tipo = TipoZanahoria.Normal;

    void OnTriggerEnter2D(Collider2D otro)
    {
        if (!otro.CompareTag("Player")) return;

        if (tipo == TipoZanahoria.Normal)
        {
            GameManager.Instancia.SumarZanahoria();
            if (AudioManager.Instancia != null) AudioManager.Instancia.Zanahoria();
        }
        else
        {
            GameManager.Instancia.SumarVida();
            if (AudioManager.Instancia != null) AudioManager.Instancia.Dorada();
        }

        Destroy(gameObject);
    }
}
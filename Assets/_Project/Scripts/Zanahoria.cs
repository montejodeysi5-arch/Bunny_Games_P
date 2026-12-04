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
            // Suma zanahoria normal
            if (GameManager.Instancia != null)
            {
                GameManager.Instancia.SumarZanahoria();
            }
            if (AudioManager.Instancia != null) AudioManager.Instancia.Zanahoria();
        }
        else
        {
            // Zanahoria dorada: Solo suma vida si no estamos al máximo
            if (GameManager.Instancia != null)
            {
                if (GameManager.Instancia.Vidas < 3)
                {
                    GameManager.Instancia.SumarVida();
                    if (AudioManager.Instancia != null) AudioManager.Instancia.Dorada();
                }
                else
                {
                    Debug.Log("Zanahoria dorada: Vidas al máximo.");
                }
            }
        }

        Destroy(gameObject);
    }
}
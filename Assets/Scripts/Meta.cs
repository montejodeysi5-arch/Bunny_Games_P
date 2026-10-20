using UnityEngine;

public class Meta : MonoBehaviour
{
    bool completado;

    void OnTriggerEnter2D(Collider2D otro)
    {
        if (completado || !otro.CompareTag("Player")) return;
        completado = true;

        var gm = GameManager.Instancia;
        Debug.Log($"NIVEL COMPLETADO | Zanahorias {gm.Zanahorias}/{gm.ZanahoriasMeta} | Vidas {gm.Vidas}");
    }
}
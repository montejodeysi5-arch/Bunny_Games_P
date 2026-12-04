using UnityEngine;
using UnityEngine.SceneManagement;

public class PortalNivel : MonoBehaviour
{
    [SerializeField] string nombreSiguienteEscena; 

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Le decimos al GameManager que completamos el nivel
            if (GameManager.Instancia != null)
            {
                GameManager.Instancia.CompletarNivel();
            }
            
            // Hacemos la espera de 3 segundos y cargamos la siguiente escena
            StartCoroutine(EsperarYCambiarNivel());
        }
    }

    private System.Collections.IEnumerator EsperarYCambiarNivel()
    {
        Time.timeScale = 0f; 
        yield return new WaitForSecondsRealtime(3f); // Espera 3 segundos
        Time.timeScale = 1f;
        SceneManager.LoadScene(nombreSiguienteEscena);
    }
}
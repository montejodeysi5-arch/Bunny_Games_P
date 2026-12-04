using UnityEngine;
using UnityEngine.SceneManagement;

public class PortalNivel : MonoBehaviour
{
    [SerializeField] string nombreSiguienteEscena; 

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // 1. Le decimos al GameManager que completamos el nivel
            if (GameManager.Instancia != null)
            {
                GameManager.Instancia.CompletarNivel();
            }
            
            // 2. Iniciamos la espera y el cambio de escena
            StartCoroutine(EsperarYCambiarNivel());
        }
    }

    private System.Collections.IEnumerator EsperarYCambiarNivel()
    {
        // Pausamos el juego mientras se muestra el panel de "Nivel Completado"
        Time.timeScale = 0f; 
        
        // Esperamos 3 segundos (usando tiempo real, porque el juego está pausado)
        yield return new WaitForSecondsRealtime(3f); 
        
        // Quitamos la pausa y cargamos la siguiente escena
        Time.timeScale = 1f;
        SceneManager.LoadScene(nombreSiguienteEscena);
    }
}s
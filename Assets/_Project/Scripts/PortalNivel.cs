using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PortalNivel : MonoBehaviour
{
    [Header("Configuración")]
    [SerializeField] string nombreSiguienteEscena;      
    [SerializeField] GameObject panelNivelCompletado; 
    [SerializeField] float tiempoDeEspera = 3f; 

    private bool metaAlcanzada = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        
        if (other.CompareTag("Player") && !metaAlcanzada)
        {
            metaAlcanzada = true; 

            
            if (panelNivelCompletado != null)
                panelNivelCompletado.SetActive(true);

            
            StartCoroutine(EsperarYCambiarNivel());
        }
    }

    private System.Collections.IEnumerator EsperarYCambiarNivel()
    {
        
        Time.timeScale = 0f;

       
        yield return new WaitForSecondsRealtime(tiempoDeEspera);

        
        Time.timeScale = 1f;
        SceneManager.LoadScene(nombreSiguienteEscena);
    }
}
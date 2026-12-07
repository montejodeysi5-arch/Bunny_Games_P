using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    [Header("Paneles")]
    [SerializeField] GameObject panelOpciones; 

    [Header("Sonido")]
    [SerializeField] Toggle toggleSonido; 

    void Start()
    {
        // --- ESTO ES LO NUEVO Y DEFINITIVO ---
        // Buscamos el botón de Start por su nombre exacto en la escena y le decimos que ejecute "Jugar"
        // Nota: Asegúrate de que el botón en tu escena se llame exactamente "BotonStart" (o cámbialo aquí)
        GameObject botonStartObj = GameObject.Find("BotonStart"); 
        if (botonStartObj != null)
        {
            Button btn = botonStartObj.GetComponent<Button>();
            if (btn != null)
            {
                btn.onClick.RemoveAllListeners(); // Limpiamos cualquier error anterior
                btn.onClick.AddListener(Jugar);  // Le decimos: al hacer clic, ejecuta Jugar
                Debug.Log("Botón START conectado por código exitosamente.");
            }
            else
            {
                Debug.LogError("El objeto 'BotonStart' no tiene un componente Button.");
            }
        }
        else
        {
            Debug.LogError("No se encontró ningún objeto llamado 'BotonStart' en la escena.");
        }
        // -------------------------------------

        // Sincronizamos el Toggle con el estado actual del audio
        if (toggleSonido != null)
        {
            if (AudioListener.volume == 0f) 
                toggleSonido.isOn = true;
            else 
                toggleSonido.isOn = false;
        }
    }

    // Función para el botón START
    public void Jugar()
    {
        // Forzamos la carga por índice (el 1 es Pieza1_Montejo)
        SceneManager.LoadScene(1); 
    }

    public void AbrirOpciones()
    {
        if (panelOpciones != null)
            panelOpciones.SetActive(true);
    }

    public void CerrarOpciones()
    {
        if (panelOpciones != null)
            panelOpciones.SetActive(false);
    }

    public void CambiarSonido(bool muteado)
    {
        if (muteado) 
            AudioListener.volume = 0f; 
        else 
            AudioListener.volume = 1f; 
    }

    public void SalirJuego()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit(); 
    }
}
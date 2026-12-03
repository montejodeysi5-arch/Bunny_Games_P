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
        // Sincronizamos el Toggle con el estado actual del audio al iniciar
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
        // Asegúrate de que el nombre coincida con tu escena del nivel 1
        SceneManager.LoadScene("Pieza1_Montejo"); 
    }

    // Función para abrir el panel de opciones
    public void AbrirOpciones()
    {
        if (panelOpciones != null)
            panelOpciones.SetActive(true);
    }

    // Función para cerrar el panel de opciones
    public void CerrarOpciones()
    {
        if (panelOpciones != null)
            panelOpciones.SetActive(false);
    }

    // Función para el Toggle de sonido
    public void CambiarSonido(bool muteado)
    {
        if (muteado) 
            AudioListener.volume = 0f; // Apaga todo el audio del juego
        else 
            AudioListener.volume = 1f; // Prende todo el audio
    }

    // Función para el botón EXIT
    public void SalirJuego()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit(); 
    }
}
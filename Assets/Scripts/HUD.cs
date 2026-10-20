using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class HUD : MonoBehaviour
{
    [SerializeField] TMP_Text textoZanahorias;
    [SerializeField] Image[] corazones;
    [SerializeField] GameObject panelGameOver;
    [SerializeField] GameObject panelNivelCompleto;
    [SerializeField] TMP_Text textoResumen;

    bool finMostrado;

    void Start()
    {
        panelGameOver.SetActive(false);
        panelNivelCompleto.SetActive(false);
    }

    void Update()
    {
        var gm = GameManager.Instancia;
        if (gm == null) return;

        textoZanahorias.text = $"Zanahorias: {gm.Zanahorias}/{gm.ZanahoriasMeta}";

        for (int i = 0; i < corazones.Length; i++)
            corazones[i].enabled = i < gm.Vidas;

        if (finMostrado) return;

        if (gm.NivelCompleto)
        {
            textoResumen.text = $"Zanahorias: {gm.Zanahorias}/{gm.ZanahoriasMeta}   Vidas: {gm.Vidas}";
            Mostrar(panelNivelCompleto);
        }
        else if (gm.Vidas <= 0)
        {
            Mostrar(panelGameOver);
        }
    }

    void Mostrar(GameObject panel)
    {
        finMostrado = true;
        panel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Reintentar()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
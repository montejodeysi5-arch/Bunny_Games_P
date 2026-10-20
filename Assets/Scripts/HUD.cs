using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HUD : MonoBehaviour
{
    [SerializeField] TMP_Text textoZanahorias;
    [SerializeField] Image[] corazones;

    void Update()
    {
        var gm = GameManager.Instancia;
        if (gm == null) return;

        textoZanahorias.text = $"Zanahorias: {gm.Zanahorias}/{gm.ZanahoriasMeta}";

        for (int i = 0; i < corazones.Length; i++)
            corazones[i].enabled = i < gm.Vidas;
    }
}
using UnityEngine;

public class AnimadorSprites : MonoBehaviour
{
    [SerializeField] SpriteRenderer visual;
    [SerializeField] Rigidbody2D cuerpo;
    [SerializeField] Sprite[] quieto;
    [SerializeField] Sprite[] correr;
    [SerializeField] Sprite salto;
    [SerializeField] Sprite caida;
    [SerializeField] float cuadrosQuieto = 3f;
    [SerializeField] float cuadrosCorrer = 10f;

    void Update()
    {
        if (visual == null || cuerpo == null) return;

        Vector2 v = cuerpo.linearVelocity;
        Sprite s;

        // Seleccionamos la animación dependiendo del movimiento del personaje.
        if (v.y > 0.5f && salto != null) s = salto;
        else if (v.y < -0.5f && caida != null) s = caida;
        else if (Mathf.Abs(v.x) > 0.1f && correr.Length > 0)
            s = Cuadro(correr, cuadrosCorrer);
        else
            s = Cuadro(quieto.Length > 0 ? quieto : correr, cuadrosQuieto);

        if (s != null) visual.sprite = s;
    }

    Sprite Cuadro(Sprite[] lista, float porSegundo)
    {
        if (lista == null || lista.Length == 0) return null;
        int i = (int)(Time.time * porSegundo) % lista.Length;
        return lista[i];
    }
}
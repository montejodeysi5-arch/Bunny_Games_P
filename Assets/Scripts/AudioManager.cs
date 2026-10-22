using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instancia;

    [SerializeField] AudioSource fuenteEfectos;
    [SerializeField] AudioClip salto;
    [SerializeField] AudioClip zanahoria;
    [SerializeField] AudioClip dorada;
    [SerializeField] AudioClip dano;
    [SerializeField] AudioClip victoria;
    [SerializeField] AudioClip gameOver;

    void Awake()
    {
        Instancia = this;
    }

    public void Salto()      { Tocar(salto); }
    public void Zanahoria()  { Tocar(zanahoria); }
    public void Dorada()     { Tocar(dorada); }
    public void Dano()       { Tocar(dano); }
    public void Victoria()   { Tocar(victoria); }
    public void GameOver()   { Tocar(gameOver); }

    void Tocar(AudioClip clip)
    {
        if (clip != null && fuenteEfectos != null)
            fuenteEfectos.PlayOneShot(clip);
    }
}
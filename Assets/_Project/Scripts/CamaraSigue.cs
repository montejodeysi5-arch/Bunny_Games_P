using UnityEngine;

public class CamaraSigue : MonoBehaviour
{
    [SerializeField] Transform objetivo;
    [SerializeField] float suavidad = 5f;
    [SerializeField] Vector3 desfase = new Vector3(0, 1, -10);

    void LateUpdate()
    {
        if (objetivo == null) return;
        transform.position = Vector3.Lerp(
            transform.position,
            objetivo.position + desfase,
            suavidad * Time.deltaTime);
    }
}
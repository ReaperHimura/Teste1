using UnityEngine;

public class Girar : MonoBehaviour
{
    public float velocidade = 100f;
    void Update()
    {
        transform.Rotate(0, 0, velocidade * Time.deltaTime);
    }
}

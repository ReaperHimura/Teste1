using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Luz : MonoBehaviour
{
    public Light luz;
    public LayerMask camadaDoPlayer;
    public float intensidadeMinima = 0.0f;
    public float intensidadeMaxima = 1.0f;
    public float velocidadePiscar = 1.0f;
    public float alcanceDoRaycast = 10f;

    void Update()
    {
        Ray raio = new Ray(transform.position, transform.forward);
        RaycastHit hitInfo;
        // Calcula a intensidade usando Mathf.PingPong para criar uma variação periódica
        float intensidade = Mathf.PingPong(Time.time * velocidadePiscar, intensidadeMaxima - intensidadeMinima) + intensidadeMinima;

        // Aplica a intensidade à luz
        luz.intensity = intensidade;
        if (Physics.Raycast(raio, out hitInfo, alcanceDoRaycast, camadaDoPlayer))
        {
            if (hitInfo.collider.CompareTag("Player"))
            {
                Debug.Log("Player detectado!");
                luz.intensity = 0;
            }
        }
    }
}

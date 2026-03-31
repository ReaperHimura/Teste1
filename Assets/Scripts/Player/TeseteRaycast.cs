using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TeseteRaycast : MonoBehaviour
{
    
    // Update is called once per frame
    void Update()
    {
        // Define a direção do raycast (para frente)
        Vector3 direcao = transform.forward;

        // Define o comprimento máximo do raycast
        float comprimentoMaximo = 10f;

        // Faz o Raycast a partir da posição do jogador na direção especificada
        RaycastHit hit;
        if (Physics.Raycast(transform.position, direcao, out hit, comprimentoMaximo))
        {
            // Verifica se o raycast atingiu algum objeto
            Debug.Log("O jogador atingiu o objeto: " + hit.collider.gameObject.name);

            // Aqui você pode adicionar o comportamento que deseja quando o jogador atinge um objeto
        }
    }
}

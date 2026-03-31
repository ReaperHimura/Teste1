using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Inimigo2 : MonoBehaviour
{
    public Transform[] waypoints; // Array de pontos predeterminados
    public float moveSpeed = 3f; // Velocidade de movimento
    public float waitTime = 3f; // Tempo de espera em cada ponto

    private int currentWaypointIndex = 0; // Índice do ponto atual
    private Transform currentWaypoint; // Ponto atual
    private bool isWaiting = false; // Indicador de espera

    private void Start()
    {
        if (waypoints.Length > 0)
        {
            currentWaypoint = waypoints[currentWaypointIndex];
            transform.position = currentWaypoint.position;
        }
    }

    private void Update()
    {
        if (!isWaiting && waypoints.Length > 0)
        {
            // Move o inimigo em direção ao ponto atual
            transform.position = Vector3.MoveTowards(transform.position, currentWaypoint.position, moveSpeed * Time.deltaTime);

            // Verifica se o inimigo chegou ao ponto atual
            if (transform.position == currentWaypoint.position)
            {
                // Espera por 3 segundos antes de prosseguir para o próximo ponto
                StartCoroutine(WaitAndMoveToNextPoint());
            }
        }
    }

    private IEnumerator WaitAndMoveToNextPoint()
    {
        isWaiting = true;
        yield return new WaitForSeconds(waitTime);

        // Verifica se ainda há pontos restantes
        if (currentWaypointIndex < waypoints.Length - 1)
        {
            currentWaypointIndex++;
            currentWaypoint = waypoints[currentWaypointIndex];
            isWaiting = false;
        }
        else
        {
            // Chegou ao último ponto, reinicia para o primeiro ponto
            currentWaypointIndex = 0;
            currentWaypoint = waypoints[currentWaypointIndex];
            isWaiting = false;
        }
    }
}

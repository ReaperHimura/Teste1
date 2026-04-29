using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SpawnInimigo : MonoBehaviour
{
    public GameObject Inimigo;
    public Transform P1;
    public Transform P2;
    public Transform P3;
    public Transform P4;
    private int spawnCount;
    public int Contador = 0;
    private void Start()
    {
        spawnCount = Random.Range(1, 4);

    }
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player") && Contador == 0)
        {
           // Instantiate(Inimigo, P1.position, Quaternion.identity);
            Contador++;
            if (spawnCount == 1 && Contador == 1)
            {
                Instantiate(Inimigo, P4.position, Quaternion.identity);
                //Debug.Log("Inimigo P4");
                Contador++;
            }
            if (spawnCount == 2 && Contador == 1)
            {
                Instantiate(Inimigo, P1.position, Quaternion.identity);
               // Debug.Log("Inimigo P1");
                Contador++;
            }


            if (spawnCount == 3 && Contador == 1)
            {
                Instantiate(Inimigo, P2.position, Quaternion.identity);
                //Debug.Log("Inimigo P2");
                Contador++;
            }
            if (spawnCount == 4 && Contador == 1)
            {
                Instantiate(Inimigo, P3.position, Quaternion.identity);
               // Debug.Log("Inimigo P3");
                Contador++;
            }
        }
    }
}

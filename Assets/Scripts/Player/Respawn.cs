using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Respawn : MonoBehaviour
{
    [SerializeField] GameObject Player;
    public int respawnCount;
    [SerializeField] GameObject P1;
    [SerializeField] GameObject P2;
    [SerializeField] GameObject P3;
    [SerializeField] GameObject P4;

   // [SerializeField] GameObject Parede;
    public float viraCount;
    private void Start()
    {
        
        viraCount = Random.Range(1, 3);
        respawnCount = Random.Range(1, 6);
        

    }
    private void Update()
    {
       
        if (transform.position.y <= 70)
        {
            Respawnar();
        }
    }
    public void Respawnar()
    {
        viraCount = Random.Range(1, 3);
        respawnCount = Random.Range(1, 6);

        if (viraCount == 1)
        {
            transform.Rotate(0, 90, 0);
            Debug.Log("90");
        }
        else
        {
            transform.Rotate(0, 0, 0);
            Debug.Log("0");
        }

        if (respawnCount == 1)
        {
            Player.transform.position = P1.transform.position;
            Debug.Log("Estou no 1");

        }
        if (respawnCount == 2)
        {
            Player.transform.position = P2.transform.position;
            Debug.Log("Estou no 2");
        }
        if (respawnCount == 3)
        {
            Player.transform.position = P3.transform.position;
            Debug.Log("Estou no 3");
        }
        if (respawnCount == 4)
        {
            Player.transform.position = P4.transform.position;
            Debug.Log("Estou no 4");
        }
        else
        {
            Player.transform.position = P1.transform.position;
        }
    }
}

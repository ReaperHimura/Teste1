using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawn : MonoBehaviour
{
    [SerializeField] GameObject Player;
    [SerializeField] GameObject NoClip;
    public Transform P1;
    public Transform P2;
    public Transform P3;
    public Transform P4;
    public Transform P5;
    public Transform P6;
    public Transform P7;
    public Transform P8;
    private int spawnCount;
    private void Start()
    {
        spawnCount = Random.Range(1, 4);       
    }
     void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            if (spawnCount == 1)
            {
                collision.gameObject.transform.position = P1.position; 
                NoClip.transform.position = P5.position;
                Debug.Log("Encostei no Player1");
            }
            if (spawnCount == 2)
            {
                collision.gameObject.transform.position = P2.position;
                NoClip.transform.position = P6.position;
                Debug.Log("Encostei no Player2");
            }
            if (spawnCount == 3)
            {
                collision.gameObject.transform.position = P3.position;
                NoClip.transform.position = P7.position;
                Debug.Log("Encostei no Player3");
            }
            if (spawnCount == 4)
            {
                collision.gameObject.transform.position = P4.position;
                NoClip.transform.position = P8.position;
                Debug.Log("Encostei no Player4");
            }           
        }      
    }   
}

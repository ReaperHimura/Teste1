using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TpLoby : MonoBehaviour
{
    [SerializeField] GameObject Player;
    public Transform P1;
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Colidi com o player");
            collision.gameObject.transform.position = P1.position;
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Vira90 : MonoBehaviour
{
    [SerializeField] GameObject Parede;
    public float viraCount;    
    private void Start()
    {
        viraCount = Random.Range(1, 3);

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
    }
}

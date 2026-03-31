using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Botao : MonoBehaviour
{
    //trocar nome do script

    public float amplitude = 2.0f;  
    public float speed = 2.0f;      
    public float startingHeight = 91.0f; 
    private void Update()
    {       
        float offsetY = amplitude * Mathf.Sin(speed * Time.time);       
        transform.position = new Vector3(transform.position.x, startingHeight + offsetY, transform.position.z);
    }
}

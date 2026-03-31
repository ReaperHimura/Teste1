using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EntidadeNoClip : MonoBehaviour
{
    public float Contador = 0;
    public AudioSource audioSource;  
    void Start()
    {      
        audioSource = GetComponent<AudioSource>();
    }
    private void Update()
    {
        if(Contador > 1)
        {
            audioSource.mute = true;
        }
    }
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {           
            audioSource.Play();
            Contador++;
           
        }
    }  
    
}

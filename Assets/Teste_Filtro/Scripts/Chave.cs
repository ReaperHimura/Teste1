using System.Diagnostics.Contracts;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;

public class Chave : MonoBehaviour
{
    public Player player;
    public AudioSource AudioSource;
    private float contadorAudio;
    private void Update()
    {
        if(contadorAudio > 1)
        {
            AudioSource.mute = true;
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            AudioSource.Play();
            
           
            contadorAudio++;
            player.Chave = 1;
        }
    }
}

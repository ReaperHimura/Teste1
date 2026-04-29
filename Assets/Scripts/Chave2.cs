using System.Diagnostics.Contracts;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
public class Chave2 : MonoBehaviour
{
    public Player player;
    public AudioSource AudioSource;
    public GameObject chaveItem2;
    //public GameObject objetivo;
    public GameObject objetivoTexto;
    //public GameObject objetivoTexto2;
    private float contadorAudio;
    //public float timer = 0f;
   // private bool timerActive = false;
    
    

    // Update is called once per frame
    void Update()
    {
        adicionaContador2();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Player") && player.Chave == 1)
        {
            AudioSource.Play();
            chaveItem2.SetActive(true);
            contadorAudio++;
            player.Chave = 2;
            objetivoTexto.SetActive(true);
            Vector3 escala = transform.localScale;
            escala.x = 0.5f;
            transform.localScale = escala;
            //timerActive = true;
        }
        
    }
    void adicionaContador2()
    {
        if (contadorAudio > 1)
        {
            AudioSource.mute = true;
        }
    }

}

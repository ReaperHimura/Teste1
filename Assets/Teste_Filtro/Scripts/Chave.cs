using System.Diagnostics.Contracts;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class Chave : MonoBehaviour
{
    public Player player;
    public AudioSource AudioSource;
    public GameObject chaveItem;
   // public GameObject chaveItem2;
    //public GameObject objetivo;
    public GameObject objetivoTexto;
    //public GameObject objetivoTexto2;
   // public GameObject objetivoTexto3;
   // public GameObject objetivoTexto4;
    private float contadorAudio;

    public float timer = 0f;
    private bool timerActive = false;

    private void Update()
    {
        adicionaContador();
        timerTexto2();
    }
   
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Player") && player.Chave == 0)
        {
            AudioSource.Play();
            chaveItem.SetActive(true);
            contadorAudio++;
            player.Chave = 1;
            objetivoTexto.SetActive(true);
            Vector3 escala = transform.localScale;
            //Se alterar a formula para *= vc cria um portal dimensional apos algumas interações
            escala.x = 0.5f;
            transform.localScale = escala;
            timerActive = true;
        }
        /*
        if(collision.gameObject.CompareTag("Player") && player.Chave == 1)
        {
            AudioSource.Play();
            chaveItem2.SetActive(true);

            contadorAudio++;
            player.Chave = 2;
            objetivoTexto3.SetActive(true);
            Vector3 escala = transform.localScale;
            //Se alterar a formula para *= vc cria um portal dimensional apos algumas interações
            escala.x = 0.5f;
            transform.localScale = escala;
            timerActive = true;
        }
        */
    }
    void adicionaContador()
    {
        if (contadorAudio > 1)
        {
            AudioSource.mute = true;
        }
    }
    void timerTexto2()
    {
        if (timerActive)
        {
           
            timer += Time.deltaTime;
            if (timer >= 5)
            {
              objetivoTexto.SetActive (false);
              //objetivoTexto2.SetActive(true);
              timerActive = false;
              contadorAudio = 0;
            }
           
        }
    }
}

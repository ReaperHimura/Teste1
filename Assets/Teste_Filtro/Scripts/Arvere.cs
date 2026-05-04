using UnityEngine;
using UnityEngine.SceneManagement;

public class Arvere : MonoBehaviour
{
    public Player player;
    public GameObject PainelDesafio;
    public GameObject PainelVitoria;

    public GameObject Paredes;
    //public GameObject FimDaDemo;
    public float timer = 0f;
    private bool timerActive = false;

    private void Start()
    {
        player.Chave = 0;
       // timer = 0f;
        PainelDesafio.SetActive(true);
        PainelVitoria.SetActive(false);
        Paredes.SetActive(true);
    }
    private void Update()
    {
        VoltaAoComeco();
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player") && player.Chave == 1)
        {
            //player.Chave = 0;
            PainelDesafio.SetActive(false);
            PainelVitoria.SetActive(true);

            //timer = 0f;
            timerActive = true;

        }
        else
        {
            Debug.Log("Chave n encontrada");
        }
        
        if (collision.gameObject.CompareTag("Player") && player.Chave == 2)
        {
            SceneManager.LoadScene("Fim");
            Debug.Log("Objetivo 2 concluido"); 
            //timer += Time.deltaTime;
           

        }
        else
        {
            Debug.Log("Chave 2 n encontrada");
        }
        

    }
    
    void VoltaAoComeco()
    {
        if(timerActive && player.Chave == 1)
        {
           // Cursor.visible = true;
            timer += Time.deltaTime;
            if (timer >= 5)
            {
                //SceneManager.LoadScene("Menu");
                Paredes.SetActive(false);  
                
                //timer = 0;
                
            }
        }

        /*
        if (timer >= 5 && player.Chave ==2)
        {
            SceneManager.LoadScene("Menu");
        }
        else
        {
            Debug.Log("Não temops a chave 2");
        }
        */

    }
}

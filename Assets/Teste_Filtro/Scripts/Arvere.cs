using UnityEngine;
using UnityEngine.SceneManagement;

public class Arvere : MonoBehaviour
{
    public Player player;
    public GameObject PainelDesafio;
    public GameObject PainelVitoria;
    //public GameObject FimDaDemo;
    public float timer = 0f;
    private bool timerActive = false;

    private void Start()
    {
       // timer = 0f;
        PainelDesafio.SetActive(true);
        PainelVitoria.SetActive(false);
        
    }
    private void Update()
    {
        VoltaAoComeco();
    }
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Player") && player.Chave == 1)
        {
            player.Chave = 0;
            PainelDesafio.SetActive(false);
            PainelVitoria.SetActive(true);

            //timer = 0f;
            timerActive = true;
           
        } 
       
    }
    void VoltaAoComeco()
    {
        if(timerActive)
        {
           // Cursor.visible = true;
            timer += Time.deltaTime;
            if (timer >= 5)
            {
                SceneManager.LoadScene("Menu");
               
            }
        }
       
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AumentaParede1 : MonoBehaviour
{
    public GameObject Parede;
    private float Aumento = 0f;
    public float timer = 0f;
    private bool timerActive = false;
    void Update()
    {
        if(timerActive)
        {
            timer += Time.deltaTime;

            if(timer >= 5)

            {
                timerActive = false;
                Aumento = 0f;
            }
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            StartTimer();
        }

    }
    private void MudaEscala()
    {      
        Parede.transform.localScale += new Vector3(Aumento, 0f, 0f);
    }
    private void StartTimer()
    {
        timer = 0f;
        timerActive = true;
        Debug.Log("TimerIniciado");
        Aumento = 29f;
        MudaEscala();
    }
}

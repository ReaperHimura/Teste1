using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DesativaCollider : MonoBehaviour
{
    public BoxCollider boxCollider;
    public float timer = 0f;
    private bool timerActive = false;

    public void Update()
    {
        if(timerActive)
        {
            timer += Time.deltaTime;
            if (timer >= 5f)
            {
                timerActive = false;
                boxCollider.enabled = true;
                Debug.Log("O Tempo Acabou");
            }

        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            boxCollider.enabled = false;
            Debug.Log("O collider foi desativado");
            StartTimer();
           
        }
       
    }
    private void StartTimer()
    {
        timer = 0f;
        timerActive = true;
        Debug.Log("TimerIniciado");
    }
}

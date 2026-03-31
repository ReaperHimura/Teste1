using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NoClip : MonoBehaviour
{
    public CapsuleCollider capsuleCollider;
    public Rigidbody rb;
    public float NoClipCount;
    public float AtivaNoClip = 0;
    [SerializeField] GameObject player;  
    public float timer = 0f;
    private bool timerActive = false;
    private void Start()
    {
        NoClipCount = Random.Range(1, 9);
        CarregarNoClip();
    }
    void Update()
    {
        if(AtivaNoClip >= 1)
        {
            if (Input.GetKeyDown(KeyCode.X) && NoClipCount > 0)
            {
                StartTimer();
                NoClipCount--;
            }
            if (timerActive)
            {
                timer += Time.deltaTime;
                if (timer <= 4.9)
                {
                    capsuleCollider.enabled = false;
                    rb.useGravity = false;

                }
                if (timer >= 5f)
                {
                    timerActive = false;
                    capsuleCollider.enabled = true;
                    rb.useGravity = true;
                    Debug.Log("O Tempo Acabou");
                }
            }
        }        
        ResetNoClip();                   
    }
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("NoClip"))
        {
            AtivaNoClip++;
            SalvarNoClip();
        }
        if(collision.gameObject.CompareTag("ChaoLoby"))
        {
            SalvarNoClip();
            CarregarNoClip();          
        }


    }
    private void StartTimer()
    {
        timer = 0f; 
        timerActive = true; 
        Debug.Log("TimerIniciado");
    }  
    private void ResetNoClip()
    {
        if (transform.position.y <= -4.9)
        {
            NoClipCount++;
        }
    }
    public void SalvarNoClip()
    {
        PlayerPrefs.SetFloat("AtivaNoClip", AtivaNoClip);
        PlayerPrefs.Save();
       
    }
    public void CarregarNoClip()
    {
        AtivaNoClip = PlayerPrefs.GetFloat("AtivaNoClip");
    }
}

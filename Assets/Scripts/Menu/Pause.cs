using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pause : MonoBehaviour
{
    //[SerializeField] GameObject painelSensibilidade;
    private bool isPaused = false;
    private bool isSair = false;
    [SerializeField] GameObject painelPause;
    [SerializeField] GameObject painelSair;
    void Update()
    {      
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
            sair();
        }
    }
    void sair()
    {
        isSair = !isSair;
        if(isSair)
        {
            painelSair.SetActive(true);
            
        }
        else
        {
            painelSair.SetActive(false);
          
        }
    }
    void TogglePause()
    {
      
        isPaused = !isPaused;      
        if (isPaused)
        {
            Time.timeScale = 0f; 
            painelPause.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            // painelSair.SetActive(true);
            //painelSensibilidade.SetActive(true);
        }
        else
        {
            Time.timeScale = 1f; 
            painelPause.SetActive(false);
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            //painelSair.SetActive(false);
            //painelSensibilidade.SetActive(false);
        }       
    }
}

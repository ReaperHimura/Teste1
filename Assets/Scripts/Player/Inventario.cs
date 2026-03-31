using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Inventario : MonoBehaviour
{   
    public GameObject inventario;
    public GameObject competencinoClip;
    public GameObject competenciaTP;
    public float contador = 0;
    public float contadorCompetencias = 0;
    public float ContaLoby = 0;
    private void Start()
    {
        CarregarInformacoesDoJogador();
    }
    void Update()
    {
        InventarioManager();
    
        if (contadorCompetencias == 1)
        {
            competencinoClip.SetActive(true);
        }
        /*
        if(contadorCompetencias == 2)
        {
            competenciaTP.SetActive(true);
        }
        */
    }
    private void InventarioManager()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            inventario.SetActive(true);
            contador++;
            TogglePause();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        if (Input.GetKeyUp(KeyCode.E) && contador == 2)
        {
            inventario.SetActive(false);
            contador = 0;
            TogglePause();
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
    void TogglePause()
    {
        if (contador == 1)
        {
            Time.timeScale = 0f;
        }
        if (contador == 0)
        {
            Time.timeScale = 1f;
        }
    }
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("NoClip"))
        {
            contadorCompetencias = 1;

        }
        /*
        if (collision.gameObject.CompareTag("Telepor"))
        {
            contadorCompetencias = 2;
        }
        */
        if (collision.gameObject.CompareTag("Fim"))
        {           
            SalvarInformacoesDoJogador();
        }
        if(collision.gameObject.CompareTag("ChaoLoby") && ContaLoby == 0)
        {
            PlayerPrefs.DeleteAll();
            ContaLoby++;
        }
        if (collision.gameObject.CompareTag("TP1"))
        {
            SalvarInformacoesDoJogador();
        }
    }
    //corrigir
    public void SalvarInformacoesDoJogador()
    {
        PlayerPrefs.SetFloat("contadorCompetencias", contadorCompetencias);
        PlayerPrefs.Save();
    }
    public void CarregarInformacoesDoJogador()
    {        
        contadorCompetencias = PlayerPrefs.GetFloat("contadorCompetencias");             
    }


}

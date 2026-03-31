using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;



public class Teleporte : MonoBehaviour
{
    public float Distancia = 5;
    private bool colidiu = false;
    public GameObject Player;
    private RaycastHit hit;

    public float AtivaTP = 0;
    private void Start()
    {
        CarregarTP();
    }
    private void Update()
    {
        if (Physics.Raycast(transform.position, transform.forward, Distancia))
        {
            colidiu = true;
            Teleporti();
        }
        //Debug.Log(+Distancia);
    }
    public void Adiciona()
    {
        AtivaTP++;      
    }
    private void Teleporti()
    {
        if(AtivaTP == 1)
        {
            if (Input.GetKeyDown(KeyCode.F) && colidiu == true)
            {
               
                Vector3 direcao = transform.forward;
                RaycastHit hit;
                if (Physics.Raycast(transform.position, direcao, out hit, Distancia))
                {
                    Debug.Log("esta no alcance");
                    if (hit.collider != null)
                    {
                        Player.transform.position = hit.point;
                    }

                }
            }

        }
        else
        {
           // Debug.Log("vc ainda não pode telerpotar");
        }       
    }
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Teste"))
        {
            SalvarTP();           
        }
        if (collision.gameObject.CompareTag("ChaoLoby"))
        {
            SalvarTP();
            CarregarTP();
        }
    }
    public  void SalvarTP()
    {
        PlayerPrefs.SetFloat("AtivaTP", AtivaTP);
        PlayerPrefs.Save();
       // Debug.Log("O teleporte foi salvo");

    }
    public void CarregarTP()
    {
        AtivaTP = PlayerPrefs.GetFloat("AtivaTP");
    }
}

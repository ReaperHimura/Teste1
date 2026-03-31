using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;


public class Menu : MonoBehaviour
{
  

    [SerializeField] private string nomeDoLevel;
    [SerializeField] private GameObject painelMenuPrincipal;
    [SerializeField] private GameObject painelConfiguracoes;
    [SerializeField] private GameObject painelCreditos;
    [SerializeField] private GameObject painelControles;
    [SerializeField] public List<Canvas> canvas;
    public GameObject painel;
    private void Start()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
   
    public void Jogar()
    {

        //SceneManager.LoadScene("Loby");
        SceneManager.LoadScene("Mundo1");
        Cursor.visible = false;

    }
    public void AbrirConfiguracoes()
    {
        painelMenuPrincipal.SetActive(false);
        painelConfiguracoes.SetActive(true);
    }
    public void FecharConfiguracoes()
    {
        painelMenuPrincipal.SetActive(true);
        painelConfiguracoes.SetActive(false);
    }
    public void AbrirCreditos()
    {
        painelCreditos.SetActive(true);
        painelMenuPrincipal.SetActive(false);
    }
    public void FecharCreditos()
    {
        painelMenuPrincipal.SetActive(true);
        painelCreditos.SetActive(false);
    }
    public void AbrirControles()
    {
        painelControles.SetActive(true);
        painelMenuPrincipal.SetActive(false);
    }
    public void FecharControles()
    {
        painelMenuPrincipal.SetActive(true);
        painelControles.SetActive(false);
    }
    public void Sair()
    {
        Application.Quit();
        //Debug.Log("O jogo foi fechado");
    }
    public void Filtro()
    {
        foreach (Canvas canvas in canvas)
        {
            canvas.enabled = !canvas.enabled;

            if (canvas.enabled)
            {
                painel.SetActive(true);
            }
            else
            {
                painel.SetActive(false);
            }
        }
    }
   


}

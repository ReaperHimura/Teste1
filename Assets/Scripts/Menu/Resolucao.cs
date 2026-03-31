using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Resolucao : MonoBehaviour
{
    private const string ChaveResolucao = "ResolucaoSalva";
    public void Start()
    {
        carregarResolucao();
    }
    public void resolucao01()
    {        
        Screen.SetResolution(1920, 1080, true);
        PlayerPrefs.SetInt(ChaveResolucao, 1);              
        PlayerPrefs.Save();
       
    }
    public void resolucao02()
    {        
        Screen.SetResolution(1366, 768, true);        
        PlayerPrefs.SetInt(ChaveResolucao, 2);
        PlayerPrefs.Save();
    }
    public void resolucao03()
    {       
        Screen.SetResolution(1280, 720, true);      
        PlayerPrefs.SetInt(ChaveResolucao, 3);
        PlayerPrefs.Save();
    }   
    public void Graficos01()
    {
        QualitySettings.SetQualityLevel(0, true);
    }
    public void Graficos02()
    {
        QualitySettings.SetQualityLevel(3, true);
    }
    public void Graficos03()
    {
        QualitySettings.SetQualityLevel(5, true);
    }
    public void carregarResolucao()
    {
        if (PlayerPrefs.HasKey(ChaveResolucao))
        {
            int largura = PlayerPrefs.GetInt("largura");
            int altura = PlayerPrefs.GetInt("altura");
            bool telaCheia = PlayerPrefs.GetInt("telaCheia") == 1;
            resolucao01();
            resolucao02();
            resolucao03();
        }
    }
    
}

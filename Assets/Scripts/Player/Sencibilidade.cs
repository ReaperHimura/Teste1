using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Sencibilidade : MonoBehaviour
{
    public Slider slider; 
    public float valorAtual;
    public float sensX = 120;
    public float sensY = 120;

    void Start()
    {      
        slider.onValueChanged.AddListener(AtualizarValor);
        
    }   
    void AtualizarValor(float novoValor)
    {
        valorAtual = novoValor;
        slider.value = sensX;
        slider.value = sensY;
        Debug.Log("Novo valor: " + valorAtual);        
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OpçõesBotao : MonoBehaviour
{
    [SerializeField] private GameObject voltar;

    public void Voltar()
    {
        Time.timeScale = 1f;
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class VoltarParaJogo : MonoBehaviour
{
    //[SerializeField] private GameObject VoltarJogo;
    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    public void voltar()
    {
        SceneManager.LoadScene("Loby");
    }
}

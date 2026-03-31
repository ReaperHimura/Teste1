using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Instruções : MonoBehaviour
{
    [SerializeField] private GameObject painelInstrucoes;
    public float rodar = 1;
   // private bool controleDoMouseAtivo = false;
    private void Update()
    {
        transform.Rotate(Vector3.up * rodar * Time.deltaTime);
    }  
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            SceneManager.LoadScene("Instruções");          
        }
    }
}

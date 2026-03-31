using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TPMundo1 : MonoBehaviour
{
    public float rodar = 1;
    public float amplitude = 2.0f;  // Amplitude do movimento
    public float speed = 2.0f;      // Velocidade do movimento
    public float startingHeight = 91.0f;
    private void Update()
    {
        transform.Rotate(Vector3.up * rodar * Time.deltaTime);

        float offsetY = amplitude * Mathf.Sin(speed * Time.time);

        transform.position = new Vector3(transform.position.x, startingHeight + offsetY, transform.position.z);

    }
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            SceneManager.LoadScene("Mundo1");
            Debug.Log("O jogo começou");
        }
           
    }
   
}

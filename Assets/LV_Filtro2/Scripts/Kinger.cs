using System.Collections;
using UnityEngine;
using UnityEngine.UI;


public class Kinger : MonoBehaviour
{
    //Fazer o kinger subir e sumir
    public Image imagemUI;        // Referência ao componente Image
    public Sprite[] imagens;      // Lista de imagens para alternar
    public float tempoTroca = 3f; // Tempo entre trocas
    public float velocidadeSubida = 2f;
    private bool podeSubir = false;

    private int indexAtual = 0;

    void Start()
    {
        if (imagens.Length > 0)
        {
            imagemUI.sprite = imagens[indexAtual];
            StartCoroutine(TrocarImagem());
        }
    }
    private void Update()
    {
        Subir();
    }
    public void Subir()
    {
        if (podeSubir)
        {
            transform.Translate(Vector3.up * velocidadeSubida * Time.deltaTime);
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            podeSubir = true;
        }
    }
    IEnumerator TrocarImagem()
    {
        while (true)
        {
            yield return new WaitForSeconds(tempoTroca);

            indexAtual++;
            if (indexAtual >= imagens.Length)
                indexAtual = 0;

            imagemUI.sprite = imagens[indexAtual];
        }
    }
}

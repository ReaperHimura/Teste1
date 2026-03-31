using UnityEngine;

public class Teste_X : MonoBehaviour
{
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.X))
        {
            Debug.Log("Você apertou X!");
        }
    }
}

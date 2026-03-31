
using UnityEngine;
using UnityEngine.UIElements;

public class NaoSair : MonoBehaviour
{
    public GameObject Player;
    public GameObject ancora;
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            Player.transform.position = ancora.transform.position;
           
        }
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InstanciaPlayer : MonoBehaviour
{    
    public GameObject Player;   
    void Start()
    {
        Instantiate(Player, transform.position, Quaternion.identity);
      
    }  
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnPlayer : MonoBehaviour
{
    [SerializeField] GameObject Player;
    [SerializeField] GameObject P1;
    // Start is called before the first frame update
    void Start()
    {
        Player.transform.position = P1.transform.position;
    }

}



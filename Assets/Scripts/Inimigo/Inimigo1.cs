using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Inimigo1 : MonoBehaviour
{

    private NavMeshAgent inimigo;
    private Transform point;
    public GameObject player;
    public float DistanciaPlayer = 0;
    // Start is called before the first frame update
    void Start()
    {

        player = GameObject.FindWithTag("Player");
       
    }
    // Update is called once per frame
    void Update()
    {
       
        DetectaPlayer();
        inimigo.SetDestination(point.position);
    }
    private void DetectaPlayer()
    {
        inimigo = GetComponent<NavMeshAgent>();
        //point = GameObject.Find("Player").transform;
        point = player.transform;
    }
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(this.transform.position, DistanciaPlayer);
    }
    

}

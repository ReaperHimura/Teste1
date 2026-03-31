using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using System.Runtime.CompilerServices;

public class Player : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed;
    public float DASH = 10.0f;
    public float groundDrag;
    public float airMultiplier;
    private AudioSource som;
    public bool estaNoChao = false;
    [HideInInspector] public float walkSpeed;
    [HideInInspector] public float sprintSpeed;
    [Header("Ground Check")]
    public float playerHeight;
    public LayerMask whatIsGround;
    bool grounded;
    public Transform orientation;
    float horizontalInput;
    float verticalInput;
    public float forcaPulo = 5;
    Vector3 moveDirection;
    Rigidbody rb;

    //Teleporte teleporti;
    public GameObject AdicionaTP2;
    public float Tpp;
    public Teleporte teleporte;

    //Chave para terminar o jogo 
    public float Chave = 0;
   
   
    void Start()
    {
      //  DontDestroyOnLoad(this);
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
        som = GetComponent<AudioSource>();
        // teleporte = GetComponent<Teleporte>();
     //   PlayerPrefs.DeleteAll();

    }
    private void Update()
    {
       

        grounded = Physics.Raycast(transform.position, Vector3.down, playerHeight * 0.5f + 0.3f, whatIsGround);
        MyInput();
        SpeedControl();    
        if (grounded)
        {
            rb.linearDamping = groundDrag;
        }
        else
        {
            rb.linearDamping = 0;
        }      
        Correr();
        Pular();              
    }
    private void FixedUpdate()
    {
        MovePlayer();
    }
    private void MyInput()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");
    }
    private void MovePlayer()
    {     
        moveDirection = orientation.forward * verticalInput + orientation.right * horizontalInput;  
        if (grounded)
        {
            rb.AddForce(moveDirection.normalized * moveSpeed * 10f, ForceMode.Force);
        }
        else if (!grounded)
        {
            rb.AddForce(moveDirection.normalized * moveSpeed * 10f * airMultiplier, ForceMode.Force);
        }            
    }
    private void SpeedControl()
    {
        Vector3 flatVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);      
        if (flatVel.magnitude > moveSpeed)
        {
            Vector3 limitedVel = flatVel.normalized * moveSpeed;
            rb.linearVelocity = new Vector3(limitedVel.x, rb.linearVelocity.y, limitedVel.z);
        }
    }
    private void Correr()
    {
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {         
            moveSpeed += DASH;
        }
        if (Input.GetKeyUp(KeyCode.LeftShift))
        {          
            moveSpeed -= DASH;
        }
    }
    
    private void Pular()
    {
        if(Input.GetKeyDown(KeyCode.Space) && estaNoChao == true)
        {
            GetComponent<Rigidbody>().AddForce(Vector3.up * forcaPulo, ForceMode.Impulse);
            
        }                        
        if(estaNoChao == true)
        {
            rb.mass = 2f;
        }
        if(estaNoChao == false)
        {
            rb.mass = 500f;           
        }
        
    } 
    
    private void OnCollisionEnter(Collision collision)
    {

        if(collision.gameObject.CompareTag("Teste"))
        {
            Tpp = AdicionaTP2.GetComponent<Teleporte>().AtivaTP++;
            //   Debug.Log("Colidi");
            teleporte.SalvarTP();

        }
        if(collision.gameObject.CompareTag("ChaoLoby"))
        {
            // Tpp = AdicionaTP2.GetComponent<Teleporte>().SalvarTP;
            teleporte.SalvarTP();
            teleporte.CarregarTP();
        }
    }  
    /*
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Parede"))
        {
            estaNoChao = true;
            Debug.Log("True");
        }      
    }  
    */
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Camera1 : MonoBehaviour
{    
    public Transform orientation;
    public float sensX = 120;
    public float sensY = 120;
    float xRotation;
    float yRotation;  
    // Start is called before the first frame update
    void Start()
    {       
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
       
    }
    // Update is called once per frame
    void Update()
    {      
        float mouseX = Input.GetAxisRaw("Mouse X") * Time.deltaTime * sensX;
        float mouseY = Input.GetAxisRaw("Mouse Y") * Time.deltaTime * sensY;
        yRotation += mouseX;
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        transform.rotation = Quaternion.Euler(xRotation, yRotation, 0);
        orientation.rotation = Quaternion.Euler(0, yRotation, 0);
        definiSensibilidade();
    }   
    public void definiSensibilidade()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            sensX = 200;
            sensY = 200;
            Debug.Log("1");
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            sensX = 500;
            sensY = 500;
            Debug.Log("2");
        }
        if(Input.GetKeyDown(KeyCode.Alpha3))
        {
            sensX = 1000;
            sensY = 1000;
            Debug.Log("3");
        }
    }
}

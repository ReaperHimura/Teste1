using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class FiltroDaltonico : MonoBehaviour
{
    public List<Canvas> canvass;
    public bool Ativo;

    

    void Update()
    {
        if(Input.GetKey(KeyCode.J))
        {
           // Ativo = !Ativo;

            foreach (Canvas canvas in canvass)
            {
                canvas.enabled = !canvas.enabled;
            }
        }
       
       
    }
}



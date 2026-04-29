using UnityEngine;
using UnityEngine.UI;


public class EscolheCor : MonoBehaviour
{
    public float EscCor;

    
    [Header("Configurações do Material")]
    public Material CorEscolhida;
    public Material Objetivo;
    public Material cubo2;
    public Material cubo3;

    
    [Header("Cores em Hexadecimal")]
    [SerializeField]
    [Tooltip("Cor para a tecla 1 - Digite 6 caracteres hexadecimais (ex: FF0000)")]
    public string cor1 = "FF0000";

    [SerializeField]
    [Tooltip("Cor para a tecla 2 - Digite 6 caracteres hexadecimais (ex: 00FF00)")]
    private string cor2 = "00FF00";

    [SerializeField]
    [Tooltip("Cor para a tecla 3 - Digite 6 caracteres hexadecimais (ex: 0000FF)")]
    private string cor3 = "#FFFF00";

     [Header("Preview das Cores")]
    [SerializeField]
    [Tooltip("Preview automático da cor da tecla 1")]
    private Color previewCor1 = Color.red;

    [SerializeField]
    [Tooltip("Preview automático da cor da tecla 2")]
    private Color previewCor2 = Color.green;

    [SerializeField]
    [Tooltip("Preview automático da cor da tecla 3")]
    private Color previewCor3 = Color.yellow;

    /*
    [Header("Opções")]
    [Tooltip("Cor de fallback quando o hexadecimal for inválido")]
    public Color corFallback = Color.magenta;
    */
    

    //Imagems para filtro daltonico 
    public Image Verde;
    public Image Azul;
    public Image Vermelho;
    
    public Image Verde2;
    public Image Azul2;
    public Image Vermelho2;

    //Cubo2 é o 3
    public Image Verde3;
    public Image Azul3;
    public Image Vermelho3;

    //Cubo3 é o 4
    public Image Verde4;
    public Image Azul4;
    public Image Vermelho4;

    //Cubo4 é o 5
    public Image Verde5;
    public Image Azul5;
    public Image Vermelho5;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        EscCor = Random.Range(1, 3);
    }
    // Update is called once per frame
    void Update()
    {
        DefineCor();
        CorCubo2();
        CorCubo3();
        CorCubo4();
    }
    
    void DefineCor()
    {
        if (EscCor == 1)
        {
            AtivarSprite(Verde);
            AtivarSprite2(Verde2);
            CorEscolhida.color = Color.green;
            Objetivo.color = Color.green;
        }
        if (EscCor == 2)
        {
            AtivarSprite(Vermelho);
            AtivarSprite2(Vermelho2);
            CorEscolhida.color = Color.red;
            Objetivo.color = Color.red;
        }
        if (EscCor == 3)
        {
            AtivarSprite(Azul);
            AtivarSprite2(Azul2);
            CorEscolhida.color = Color.yellow;
            Objetivo.color = Color.yellow;
        }
    }
    void CorCubo2()
    {
        if (EscCor == 1)
        {
            //AtivarSprite(Vermelho3);
            AtivarSprite3(Vermelho3);
            cubo2.color = Color.red;
        }
        if (EscCor == 2)
        {
            //AtivarSprite(Azul3);
            AtivarSprite3(Azul3);
            cubo2.color = Color.yellow;
        }
        if (EscCor == 3)
        {
            //AtivarSprite(Verde3);
            AtivarSprite3(Verde3);
            cubo2.color = Color.green;
        }
    }
    void CorCubo3()
    {
        if (EscCor == 1)
        {
            //AtivarSprite(Azul4);
            AtivarSprite4(Azul4);
            cubo3.color = Color.yellow;
        }
        if (EscCor == 2)
        {
           // AtivarSprite(Verde4);
            AtivarSprite4(Verde4);
            cubo3.color = Color.green;
        }
        if (EscCor == 3)
        {
           // AtivarSprite(Vermelho4);
            AtivarSprite4(Vermelho4);
            cubo3.color = Color.red;
        }

    }
    void CorCubo4()
    {
        if (EscCor == 1)
        {
            //AtivarSprite(Azul4);
            AtivarSprite4(Azul5);
            cubo3.color = Color.yellow;
        }
        if (EscCor == 2)
        {
            // AtivarSprite(Verde4);
            AtivarSprite4(Verde5);
            cubo3.color = Color.green;
        }
        if (EscCor == 3)
        {
            // AtivarSprite(Vermelho4);
            AtivarSprite4(Vermelho5);
            cubo3.color = Color.red;
        }

    }
    void AtivarSprite(Image spriteAtivo)
    {
        Verde.enabled = false;
        Vermelho.enabled = false;
        Azul.enabled = false;

        

        spriteAtivo.enabled = true;
    }
    void AtivarSprite2(Image spriteAtivo)
    {
        Verde2.enabled = false;
        Vermelho2.enabled = false;
        Azul2.enabled = false;

        spriteAtivo.enabled = true;
    }
    void AtivarSprite3(Image spriteAtivo)
    {
        Verde3.enabled = false;
        Vermelho3.enabled = false;
        Azul3.enabled = false;

        spriteAtivo.enabled = true;
    }
    void AtivarSprite4(Image spriteAtivo)
    {
        Verde4.enabled = false;
        Vermelho4.enabled = false;
        Azul4.enabled = false;

        spriteAtivo.enabled = true;
    }
    void AtivarSprite5(Image spriteAtivo)
    {
        Verde5.enabled = false;
        Vermelho5.enabled = false;
        Azul5.enabled = false;

        spriteAtivo.enabled = true;
    }
}

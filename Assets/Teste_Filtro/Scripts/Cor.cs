//using Unity.VisualScripting.Dependencies.Sqlite;
using UnityEngine;
using UnityEngine.UI;

public class Cor : MonoBehaviour
{
    [Header("Configurações do Material")]
    private Material materialDoObjeto;

    [Header("Cores em Hexadecimal")]
    [SerializeField]
    [Tooltip("Cor para a tecla 1 - Digite 6 caracteres hexadecimais (ex: FF0000)")]
    private string corHexTecla1 = "FF0000";

    [SerializeField]
    [Tooltip("Cor para a tecla 2 - Digite 6 caracteres hexadecimais (ex: 00FF00)")]
    private string corHexTecla2 = "00FF00";

    [SerializeField]
    [Tooltip("Cor para a tecla 3 - Digite 6 caracteres hexadecimais (ex: 0000FF)")]
    private string corHexTecla3 = "0000FF";

    [Header("Preview das Cores")]
    [SerializeField]
    [Tooltip("Preview automático da cor da tecla 1")]
    private Color previewCor1 = Color.red;

    [SerializeField]
    [Tooltip("Preview automático da cor da tecla 2")]
    private Color previewCor2 = Color.green;

    [SerializeField]
    [Tooltip("Preview automático da cor da tecla 3")]
    private Color previewCor3 = Color.blue;

    [Header("Opções")]
    [Tooltip("Cor de fallback quando o hexadecimal for inválido")]
    public Color corFallback = Color.magenta;

    //Imagems para filtro daltonico 
    public Image Verde;
    public Image Azul;
    public Image Vermelho;
    



    // Propriedades públicas para acessar as cores (opcional)
    public string CorHexTecla1
    {
        get { return corHexTecla1; }
        set
        {
            corHexTecla1 = value;
            AtualizarPreviews();
        }
    }

    public string CorHexTecla2
    {
        get { return corHexTecla2; }
        set
        {
            corHexTecla2 = value;
            AtualizarPreviews();
        }
    }

    public string CorHexTecla3
    {
        get { return corHexTecla3; }
        set
        {
            corHexTecla3 = value;
            AtualizarPreviews();
        }
    }

    void Start()
    {
        
        Renderer renderer = GetComponent<Renderer>();
        if (renderer != null)
        {
            materialDoObjeto = renderer.material;
        }
        else
        {
            //Debug.LogError("Este objeto não tem um componente Renderer!");
        }

        AtualizarPreviews();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            MudarCor(HexParaCor(corHexTecla1));
            AtivarSprite(Verde);
            //Verde.enabled = true;
            
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            MudarCor(HexParaCor(corHexTecla2));
            AtivarSprite(Vermelho);
            //Vermelho.enabled = true;
        }

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            MudarCor(HexParaCor(corHexTecla3));
            AtivarSprite(Azul);
           // Azul.enabled = true;
        }

      // AtivarSprite();

    }
    void AtivarSprite(Image spriteAtivo)
    {
        Verde.enabled = false;
        Vermelho.enabled = false;
        Azul.enabled = false;

       spriteAtivo.enabled = true;
    }

    Color HexParaCor(string hex)
    {
        // Limpa e valida o hexadecimal
        hex = hex?.Trim().TrimStart('#').ToUpper() ?? "";

        // Se estiver vazio, usa fallback
        if (string.IsNullOrEmpty(hex))
        {
           // Debug.LogWarning("Hexadecimal vazio! Usando cor de fallback.");
            return corFallback;
        }

        // Completa com zeros se necessário (ex: "F00" vira "FF0000")
        if (hex.Length == 3)
        {
            string r = hex[0].ToString();
            string g = hex[1].ToString();
            string b = hex[2].ToString();
            hex = r + r + g + g + b + b;
        }

        // Verifica se tem 6 caracteres
        if (hex.Length != 6)
        {
            Debug.LogWarning($"Hexadecimal '{hex}' inválido! Use 6 caracteres. Usando fallback.");
            return corFallback;
        }

        // Tenta converter
        if (ColorUtility.TryParseHtmlString("#" + hex, out Color cor))
        {
            return cor;
        }

        Debug.LogWarning($"Não foi possível converter '#{hex}'. Usando fallback.");
        return corFallback;
    }

    void MudarCor(Color novaCor)
    {
        if (materialDoObjeto != null)
        {
            materialDoObjeto.color = novaCor;
        }
    }

    void AtualizarPreviews()
    {
        previewCor1 = HexParaCor(corHexTecla1);
        previewCor2 = HexParaCor(corHexTecla2);
        previewCor3 = HexParaCor(corHexTecla3);
    }

    void OnValidate()
    {
        // Este método é chamado automaticamente no Editor quando valores mudam
        AtualizarPreviews();
    }

    // Método público para mudar cor programaticamente
    public void MudarCorPorTecla(int tecla)
    {
        switch (tecla)
        {
            case 1:
                MudarCor(HexParaCor(corHexTecla1));
                break;
            case 2:
                MudarCor(HexParaCor(corHexTecla2));
                break;
            case 3:
                MudarCor(HexParaCor(corHexTecla3));
                break;
            default:
                Debug.LogWarning("Tecla inválida! Use 1, 2 ou 3.");
                break;
        }
    }
}
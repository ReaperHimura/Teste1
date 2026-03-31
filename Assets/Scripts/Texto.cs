using UnityEngine;
using TMPro;
using System.Collections;

public class AlternarItalico : MonoBehaviour
{
    public TMP_Text texto;

    void Start()
    {
        StartCoroutine(TrocarEstilo());
    }

    IEnumerator TrocarEstilo()
    {
        while (true)
        {
            // alterna entre normal e itálico
            if (texto.fontStyle == FontStyles.Italic)
            {
                texto.fontStyle = FontStyles.Normal;
            }
            else
            {
                texto.fontStyle = FontStyles.Italic;
            }

            yield return new WaitForSeconds(0.25f);
        }
    }
}
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class TextCreator : MonoBehaviour
{
    public static TextMeshProUGUI viewText;
    public static bool runTextPrint;
    public static int charCount;
    [SerializeField] string transferText;
    [SerializeField] int internalCount;



    private void Update()
    {
        internalCount = charCount;
        charCount=GetComponent<TextMeshProUGUI>().text.Length;
        if (runTextPrint == true)
        {
            runTextPrint = false;
            viewText = GetComponent<TextMeshProUGUI>();
            transferText = viewText.text;
            viewText.text = "";
            StartCoroutine(RollText());
        }

    }

    IEnumerator RollText()
    {
        foreach(char c in transferText)
        {
            viewText.text += c;
            yield return new WaitForSeconds(0.03f);
        }
    }


}

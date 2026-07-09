using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CriditsToMenu : MonoBehaviour
{
    public GameObject FadeIn;
    public GameObject FadeOut;

    private void Start()
    {
        StartCoroutine(CreaditsBack());
        
    }
    
    
    IEnumerator CreaditsBack()
    {
        yield return new WaitForSeconds(6f);
        FadeOut.SetActive(true);
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene(1);
    }

}

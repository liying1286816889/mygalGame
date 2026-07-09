using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Splash : MonoBehaviour
{
    public GameObject FadeIn;
    private void Start()
    {
        StartCoroutine(SplashToMainMenu());
    }

    public IEnumerator SplashToMainMenu()
    {
        yield return  new WaitForSeconds(3f);
        SceneManager.LoadScene(1);
        FadeIn.SetActive(true);

    }
 



}

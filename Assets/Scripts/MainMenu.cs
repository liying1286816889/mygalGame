using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public GameObject FadeOut;
    public GameObject FadeIn;


    [SerializeField] GameObject menuPic1;
    [SerializeField] GameObject menuPic2;
    [SerializeField] GameObject menuPic3;
    [SerializeField] int picNum = 1;
    [SerializeField] bool isAnimating = false;
    [SerializeField] AudioSource buttonClick;

    [SerializeField] int sceneToLoad;
    [SerializeField] int saveTransferValue;


    private void Start()
    {
        
    }

    public void StartGame()
    {

        buttonClick.Play();
        FadeOut.SetActive(true);

        StartCoroutine(TransferToClassScene());
    }

    public void LoadGame()
    {
        saveTransferValue = PlayerPrefs.GetInt("LoadState");
        if (saveTransferValue > 0)
        {
            sceneToLoad = saveTransferValue + 1;
            buttonClick.Play();
            FadeOut.SetActive(true);
            StartCoroutine(LoadGameScene());
        }
    }

    public void Creadits()
    {
        buttonClick.Play();
        FadeOut.SetActive(true);
        StartCoroutine (TransferToCridits());

    }

    public void QuitGame()
    {
        buttonClick.Play();
        FadeOut.SetActive(true); 
        Application.Quit(); 
    }



    private void Update()
    {
        if (isAnimating == false)
        {
            isAnimating = true;
            StartCoroutine(RandomPic());
        }

    }

    IEnumerator RandomPic()
    {
        yield return new WaitForSeconds(1f);
        picNum = Random.Range(1, 4);
        if(picNum == 1)
        {
            menuPic1.SetActive(true);
            menuPic2.SetActive(false);
            menuPic3.SetActive(false);
            yield return new WaitForSeconds(1f);
        }
        if (picNum == 2)
        {
            menuPic1.SetActive(false);
            menuPic2.SetActive(true);
            menuPic3.SetActive(false);
            yield return new WaitForSeconds(1f);
        }

        if (picNum == 3)
        {

            menuPic1.SetActive(false);
            menuPic2.SetActive(false);
            menuPic3.SetActive(true);
            yield return new WaitForSeconds(1f);
        }

        yield return new WaitForSeconds(7f);
        menuPic1.SetActive(false);
        menuPic2.SetActive(false);
        menuPic3.SetActive(false);
        isAnimating = false;
    }

    IEnumerator TransferToClassScene()
    {
        yield return new WaitForSeconds(3f);
        SceneManager.LoadScene(2);
    }

    IEnumerator LoadGameScene()
    {
        yield return new WaitForSeconds(3f);
        SceneManager.LoadScene(sceneToLoad);
    }


    IEnumerator TransferToCridits()
    {
        yield return new WaitForSeconds(2f);
        SceneManager.LoadScene(4);
    }

}

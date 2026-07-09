using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class Scene02Event : MonoBehaviour
{

    public GameObject fadeScreenIn;
    public GameObject fadeScreenOut;
    public GameObject charKasumi;
    public GameObject charKasumiHappy;
    public GameObject charHaruka;
    public GameObject charAkane;

    public GameObject SpakeText;


    [SerializeField] string textToSpeak;
    [SerializeField] int currentTextLength;
    [SerializeField] int textLength;
    [SerializeField] GameObject mainTextObject;
    [SerializeField] GameObject nextButton;
    
    [SerializeField] GameObject charName;

    [SerializeField] GameObject treeInteract;
    [SerializeField] GameObject houseInteract;

    [SerializeField] GameObject parkDay;
    [SerializeField] GameObject parkNight;
    [SerializeField] GameObject parkDayBGM;
    [SerializeField] GameObject parkNightBGM;
    [SerializeField] int radomScene;




    private void Start()
    {
        PlayerPrefs.SetInt("LoadState", 2);


        parkDay.SetActive(false);
        parkDayBGM.SetActive(false);
        parkDay.SetActive(false);
        parkDayBGM.SetActive(false);
        radomScene = Random.Range(1, 3);
        if (radomScene == 1)
        {
            parkDay.SetActive(true);
            parkDayBGM.SetActive(true);
        }
        else
        {
            parkDay.SetActive(true);
            parkDayBGM.SetActive(true);
        }



        StartCoroutine(EventStarter());
    }

    private void Update()
    {
        textLength = TextCreator.charCount;
    }

    IEnumerator EventStarter()
    {
        //事件0 
        yield return new WaitForSeconds(2f);
        fadeScreenIn.SetActive(false);
        charKasumi.SetActive(true);
        yield return new WaitForSeconds(2f);
        mainTextObject.SetActive(true);
        textToSpeak = "嘈" + "嘈" + "切" + "切" + "错" + "杂" + "弹" + "，" + "大" + "珠" + "小" + "珠" + "落" + "玉" + "盘" + "。" + "\r\n" +
                "间" + "关" + "莺" + "语" + "花" + "底" + "滑" + "，" + "幽" + "咽" + "泉" + "流" + "冰" + "下" + "难" + "。" + "\r\n" +
                "冰" + "泉" + "冷" + "涩" + "弦" + "凝" + "绝" + "，" + "凝" + "绝" + "不" + "通" + "声" + "暂" + "歇" + "。" + "\r\n";
        SpakeText.GetComponent<TextMeshProUGUI>().text = textToSpeak;
        currentTextLength = textToSpeak.Length;
        TextCreator.runTextPrint = true;


        yield return new WaitForSeconds(0.05f);
        yield return new WaitForSeconds(1f);
        yield return new WaitUntil(() => textLength == currentTextLength);
        yield return new WaitForSeconds(.5f);
        //nextButton.SetActive(true);
        

        //互动
        yield return new WaitForSeconds(2f);
        charKasumi.SetActive(false);
        mainTextObject.SetActive(false);
        treeInteract.SetActive(true);
        houseInteract.SetActive(true);

    }

    public void TreeInteract()
    {
        StartCoroutine(TreeInteractSqe());
    }
    public void HouseInteract()
    {
        StartCoroutine(HouseInteractSqe());
    }

    IEnumerator TreeInteractSqe()
    {
        //树交互
        treeInteract.SetActive(false);
        houseInteract.SetActive(false);
        charKasumi.SetActive(false);
        charKasumiHappy.SetActive(true);
        yield return new WaitForSeconds(2f);
        mainTextObject.SetActive(true);
        textToSpeak = "别" + "有" + "幽" + "愁" + "暗" + "恨" + "生" + "，" + "此" + "时" + "无" + "声" + "胜" + "有" + "声" + "。" + "\r\n" +
                "银" + "瓶" + "乍" + "破" + "水" + "浆" + "迸" + "，" + "铁" + "骑" + "突" + "出" + "刀" + "枪" + "鸣" + "。" + "\r\n" +
                "曲" + "终" + "收" + "拨" + "当" + "心" + "画" + "，" + "四" + "弦" + "一" + "声" + "如" + "裂" + "帛" + "。" + "\r\n";
        SpakeText.GetComponent<TextMeshProUGUI>().text = textToSpeak;
        currentTextLength = textToSpeak.Length;
        TextCreator.runTextPrint = true;

        yield return new WaitForSeconds(0.05f);
        yield return new WaitForSeconds(1f);
        yield return new WaitUntil(() => textLength == currentTextLength);
        yield return new WaitForSeconds(.5f);
        //nextButton.SetActive(true);
        
        //互动
        yield return new WaitForSeconds(2f);
        charKasumi.SetActive(false);
        charKasumiHappy.SetActive(false);
        mainTextObject.SetActive(false);
        treeInteract.SetActive(false);
        houseInteract.SetActive(true);
    }

    IEnumerator HouseInteractSqe()
    {
        //树交互
        treeInteract.SetActive(false);
        houseInteract.SetActive(false);
        charKasumi.SetActive(false);
        charKasumiHappy.SetActive(false);
        charAkane.SetActive(true);
        yield return new WaitForSeconds(2f);

        mainTextObject.SetActive(true);
        charName.GetComponent<TextMeshProUGUI>().text = "Akane";
        textToSpeak = "东" + "船" + "西" + "舫" + "悄" + "无" + "言" + "，" + "唯" + "见" + "江" + "心" + "秋" + "月" + "白" + "。" + "\r\n" +
                "沉" + "吟" + "放" + "拨" + "插" + "弦" + "中" + "，" + "整" + "顿" + "衣" + "裳" + "起" + "敛" + "容" + "。" + "\r\n" +
                "自" + "言" + "本" + "是" + "京" + "城" + "女" + "，" + "家" + "在" + "虾" + "蟆" + "陵" + "下" + "住" + "。" + "\r\n"; SpakeText.GetComponent<TextMeshProUGUI>().text = textToSpeak;
        currentTextLength = textToSpeak.Length;
        TextCreator.runTextPrint = true;

        yield return new WaitForSeconds(0.05f);
        yield return new WaitForSeconds(1f);
        yield return new WaitUntil(() => textLength == currentTextLength);
        yield return new WaitForSeconds(.5f);
        //nextButton.SetActive(true);

        //互动
        yield return new WaitForSeconds(2f);
        charKasumi.SetActive(false);
        charKasumiHappy.SetActive(false);
        charAkane.SetActive(false);
        mainTextObject.SetActive(false);
        fadeScreenOut.SetActive(true);
        
    }


}

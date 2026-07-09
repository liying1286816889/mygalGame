using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;


public class Scene01Event : MonoBehaviour
{
    public GameObject fadeScreenIn;
    public GameObject fadeScreenOut;
    public GameObject charKasumi;
    public GameObject charKasumiHappy;
    public GameObject charHaruka;

    public GameObject SpakeText;

    [SerializeField] AudioSource girlGasp;
    [SerializeField] AudioSource girlSight;

    [SerializeField] string textToSpeak;
    [SerializeField] int currentTextLength;
    [SerializeField] int textLength;
    [SerializeField] GameObject mainTextObject;
    [SerializeField] GameObject nextButton;
    [SerializeField] int eventPos = 0;
    [SerializeField] GameObject charName;


    private void Update()
    {
        textLength = TextCreator.charCount;
    }

    private void Start()
    {
        PlayerPrefs.SetInt("LoadState", 1);
        StartCoroutine(EventStarter());
    }
    IEnumerator EventStarter()
    {
        //事件0
        yield return new WaitForSeconds(2f);
        fadeScreenIn.SetActive(true);
        charKasumi.SetActive(true);
        yield return new WaitForSeconds(2f);
        mainTextObject.SetActive(true);
        textToSpeak = "浔" + "阳" + "江" + "头" + "夜" + "送" + "客" + "，" + "枫" + "叶" + "荻" + "花" + "秋" + "瑟" + "瑟" + "。" +
        "\r\n" + "主" + "人" + "下" + "马" + "客" + "在" + "船" + "，" + "举" + "酒" + "欲" + "饮" + "无" + "管" + "弦" + "。" + "\r\n" +
        "醉" + "不" + "成" + "欢" + "惨" + "将" + "别" + "，" + "别" + "时" + "茫" + "茫" + "江" + "浸" + "月" + "。" + "\r\n";
        SpakeText.GetComponent<TextMeshProUGUI>().text = textToSpeak;
        currentTextLength = textToSpeak.Length;
        TextCreator.runTextPrint = true;
        
        girlSight.Play();
        yield return new WaitForSeconds(0.05f);
        yield return new WaitForSeconds(1f);
        yield return new WaitUntil(() => textLength == currentTextLength);
        yield return new WaitForSeconds(.5f);
        nextButton.SetActive(true);
        eventPos = 1;
    }

    IEnumerator EventOne()
    {
        //事件1 
        nextButton.SetActive(false);
        charHaruka.SetActive(true);
        SpakeText.SetActive(true);

        charName.GetComponent<TextMeshProUGUI>().text = "Haruka";
        textToSpeak = "忽" + "闻" + "水" + "上" + "琵" + "琶" + "声" + "，" + "主" + "人" + "忘" + "归" + "客" + "不" + "发" + "。" + "\r\n" +
                "寻" + "声" + "暗" + "问" + "弹" + "者" + "谁" + "？" + "琵" + "琶" + "声" + "停" + "欲" + "语" + "迟" + "。" + "\r\n" +
                "移" + "船" + "相" + "近" + "邀" + "相" + "见" + "，" + "添" + "酒" + "回" + "灯" + "重" + "开" + "宴" + "。" + "\r\n";
        SpakeText.GetComponent<TextMeshProUGUI>().text = textToSpeak;
        currentTextLength = textToSpeak.Length;
        TextCreator.runTextPrint = true;
        yield return new WaitForSeconds(0.05f);
        yield return new WaitForSeconds(1f);
        yield return new WaitUntil(() => textLength == currentTextLength);
        yield return new WaitForSeconds(.5f);
        girlGasp.Play();
        nextButton.SetActive(true);
        eventPos = 2;
    }

    IEnumerator EventTwo()
    {
        //事件2 
        nextButton.SetActive(false);
        charKasumi.SetActive(false);
        SpakeText.SetActive(true);

        charName.GetComponent<TextMeshProUGUI>().text = "Kasumi";
        textToSpeak = "千" + "呼" + "万" + "唤" + "始" + "出" + "来" + "，" + "犹" + "抱" + "琵" + "琶" + "半" + "遮" + "面" + "。" + "\r\n" +
                        "转" + "轴" + "拨" + "弦" + "三" + "两" + "声" + "，" + "未" + "成" + "曲" + "调" + "先" + "有" + "情" + "。" + "\r\n" +
                        "弦" + "弦" + "掩" + "抑" + "思" + "思" + "诉" + "，" + "似" + "诉" + "平" + "生" + "不" + "得" + "志" + "。" + "\r\n";
        SpakeText.GetComponent<TextMeshProUGUI>().text = textToSpeak;
        currentTextLength = textToSpeak.Length;
        TextCreator.runTextPrint = true;
        yield return new WaitForSeconds(0.05f);
        yield return new WaitForSeconds(1f);
        yield return new WaitUntil(() => textLength == currentTextLength);
        yield return new WaitForSeconds(.5f);

        nextButton.SetActive(true);
        eventPos = 3;
    }

    IEnumerator EventThree()
    {
        //事件3 
        nextButton.SetActive(false);
        charKasumi.SetActive(true);
        charHaruka.SetActive(false);
        charKasumiHappy.SetActive(true);
        SpakeText.SetActive(true);
        charName.GetComponent<TextMeshProUGUI>().text = "Haruka";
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

        nextButton.SetActive(true);
        eventPos = 4;
    }
    IEnumerator EventFour()
    {
        //事件4 
        nextButton.SetActive(false);
        charKasumi.SetActive(true);
        charHaruka.SetActive(false);
        charKasumiHappy.SetActive(true);
        SpakeText.SetActive(true);
        fadeScreenOut.SetActive(true);
        yield return new WaitForSeconds(4f);
        SceneManager.LoadScene(3);
        eventPos = 5;
    }

    public void NextButton()
    {
        switch(eventPos)
        {
            case 1:
                StartCoroutine(EventOne());
                break;
            case 2:
                StartCoroutine(EventTwo());
                break;
            case 3:
                StartCoroutine(EventThree());
                break;
            case 4:
                StartCoroutine(EventFour());
                break;
            default:
                break;
        }

    }

}

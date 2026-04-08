using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
//*****************************************
//创建人： MyTest 
//功能说明：
//***************************************** 
public class Test : MonoBehaviour
{
    //游戏结束面板
    public GameObject EndPanel;
    //游戏结束宝箱面板
    public GameObject ChestPanel;

    void Start()
    {
        //Invoke("ShowVictoryPanel", 3);
        //Time.timeScale = 0;
        timet();
    }

    public void TestFun()
    {
        Time.timeScale = 0;
    }


    /// <summary>
    /// 展示胜利面板
    /// </summary>
    public void ShowVictoryPanel()
    {
        if (EndPanel.transform.parent.gameObject.activeSelf)
        {
            EndPanel.SetActive(true);
            EndPanel.transform.GetChild(0).gameObject.SetActive(true);
            EndPanel.transform.GetChild(1).gameObject.SetActive(false);
            EndPanel.transform.GetChild(2).gameObject.SetActive(false);
            //1.5秒后显示全屏按钮
            StartCoroutine(Show());
            //Invoke("ShowEndPanelButton", 1.5f);
        }
        else
        {
            EndPanel.transform.parent.gameObject.SetActive(true);
        }
    }

    IEnumerator Show()
    {
        Time.timeScale = 0;

        float lastTime = 0;
        float currentTime = 0;
        float deltaTime = 0;
        float progressTime = 0;
        while (true)
        {
            lastTime = Time.realtimeSinceStartup;
            yield return null;
            currentTime = Time.realtimeSinceStartup;
            deltaTime = currentTime - lastTime;
            progressTime += deltaTime;
            Debug.Log(progressTime);
            if (progressTime >= 1.5f)
            {
                EndPanel.transform.GetChild(2).gameObject.SetActive(true);
                EndPanel.transform.GetChild(2).GetComponent<Button>().interactable = true;
                break;
            }
        }
    }

    public void timet()
    {
        Time.timeScale = 0;
        float last = 0;
        float cd = 0;
        float progresst = 0;

        while (true)
        {
            last = Time.realtimeSinceStartup;
            progresst = last - progresst;
            last = 0;
            if (cd==0)
            {
                cd++;
                continue;
            }
            Debug.Log(progresst);
            if (progresst >= 5)
            {
                Debug.Log("时间到");
                break;
            }

        }
    }
}

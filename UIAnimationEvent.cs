using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
//*****************************************
//创建人： Me 
//功能说明：UI动画帧事件
//***************************************** 
public class UIAnimationEvent : MonoBehaviour
{
    private TreasureChest tc;
    private int left = 3;

    void Start()
    {
        tc = GetComponentInParent<TreasureChest>();
    }

    public void SetSelfActiveToFalse()
    {
        Time.timeScale = 1;
        gameObject.SetActive(false);
    }

    /// <summary>
    /// 开启宝箱帧事件，显示两个按钮
    /// </summary>
    public void ShowMenuAndQuitButton()
    {
        if (tc)
        {
            tc.ShowButton();
        }
    }

    /// <summary>
    /// 游戏开始倒计时文本针事件
    /// </summary>
    public void Tex_StartLeft()
    {
        Time.timeScale = 1;
        transform.parent.gameObject.SetActive(false);
        //gameObject.SetActive(false);
    }

    /// <summary>
    /// 改变开始游戏倒计时
    /// </summary>
    public void Tex_ChangeLeftNumber()
    {
        if (left == 0)
        {
            GetComponent<Text>().text = "Start!";
        }
        else
        {
            GetComponent<Text>().text = left.ToString();
        }
        left--;
    }

}

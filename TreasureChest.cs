using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
//*****************************************
//创建人： Me
//功能说明：结算宝箱UI
//***************************************** 
public class TreasureChest : MonoBehaviour
{
    public Button chestbutton;  //宝箱点击按钮
    public Button menuButton;   //返回菜单按钮
    public Button quitButton;   //退出游戏按钮

    void Start()
    {
        menuButton.onClick.AddListener(ReturnMenu);
        quitButton.onClick.AddListener(QuitGame);
        chestbutton.gameObject.SetActive(true);
        //菜单按钮初始状态
        menuButton.gameObject.SetActive(false);
        menuButton.interactable = false;
        //退出按钮初始状态
        quitButton.gameObject.SetActive(false);
        quitButton.interactable = false;
    }

    void Update()
    {

    }


    /// <summary>
    /// 返回游戏菜单
    /// </summary>
    public void ReturnMenu()
    {
        SceneManager.LoadScene(0);
    }

    /// <summary>
    /// 退出游戏
    /// </summary>
    public void QuitGame()
    {
        GameManager.Instance.QuitGame();
    }

    /// <summary>
    /// 显示菜单和退出按钮
    /// </summary>
    public void ShowButton()
    {
        menuButton.gameObject.SetActive(true);
        menuButton.interactable = true;
        quitButton.gameObject.SetActive(true);
        quitButton.interactable = true;
    }
}

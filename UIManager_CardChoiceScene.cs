using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
//*****************************************
//创建人： Me 
//功能说明：卡牌选择场景的UI操作
//***************************************** 
public class UIManager_CardChoiceScene : MonoBehaviour
{
    public Button menuButton;
    public Button battleButton;
    public Button[] uselessButtons;
    AsyncOperation operation;   //异步加载游戏场景操作
    AsyncOperation operation1;   //异步加载菜单场景操作

    public Text tex;

    void Start()
    {
        //StartCoroutine(ReturnToMenu());
        StartCoroutine(TurnToGameScene());
        menuButton.onClick.AddListener(ChangeMenu);
        battleButton.onClick.AddListener(ButtonToGameScene);
        for (int i = 0; i < uselessButtons.Length; i++)
        {
            uselessButtons[i].onClick.AddListener(UselessButtonEvent);
        }
    }

    void Update()
    {

    } 

    /// <summary>
    /// 切换游戏场景
    /// </summary>
    /// <returns></returns>
    IEnumerator TurnToGameScene()
    {
        operation = SceneManager.LoadSceneAsync(2);
        operation.allowSceneActivation = false;
        yield return operation;
    }
    /// <summary>
    /// 切换至菜单场景
    /// </summary>
    /// <returns></returns>
    IEnumerator ReturnToMenu()
    {
        operation1 = SceneManager.LoadSceneAsync(0);
        operation1.allowSceneActivation = false;
        yield return operation1;
    }

    public void ChangeMenu()
    {
        SceneManager.LoadScene(0);
    }

    public void ButtonToMenu()
    {
        operation1.allowSceneActivation = true;
    }

    public void ButtonToGameScene()
    {
        operation.allowSceneActivation = true;
    }


    public void UselessButtonEvent()
    {
        tex.gameObject.SetActive(true);
    }


}

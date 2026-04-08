using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
//*****************************************
//创建人： Me 
//功能说明：游戏菜单场景
//***************************************** 
public class GameStarter : MonoBehaviour
{
    AsyncOperation operation;

    public AudioClip audioclip;
    public Button nextSceneButton;
    public Button quitButton;
    
    private void Awake()
    {
        //DontDestroyOnLoad(gameObject);
        
    }

    private void Start()
    {
        GameManager.Instance.PlayMusic(audioclip, 0.3f,true);
        StartCoroutine(LoadCardChoiceScene());
        //切换下一场景按钮初始状态
        nextSceneButton.gameObject.SetActive(true);
        nextSceneButton.interactable = true;
        nextSceneButton.onClick.AddListener(TurnToCardChoiceScene);
        //退出游戏按钮初始状态
        quitButton.gameObject.SetActive(true);
        quitButton.interactable = true;
        quitButton.onClick.AddListener(QuitGameButton);
    }

    void Update()
    {
    } 

    /// <summary>
    /// 按钮事件——切换至选择卡牌场景
    /// </summary>
    public void TurnToCardChoiceScene()
    {
        operation.allowSceneActivation = true;
    }

    /// <summary>
    /// 切换场景协程
    /// </summary>
    /// <returns></returns>
    IEnumerator LoadCardChoiceScene()
    {
        operation = SceneManager.LoadSceneAsync(1);
        operation.allowSceneActivation = false;
        yield return operation;
    }

    /// <summary>
    /// 按钮事件——退出游戏
    /// </summary>
    public void QuitGameButton()
    {
        Application.Quit();
    }

}

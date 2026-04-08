using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
//*****************************************
//创建人： Me 
//功能说明：UI组件事件
//***************************************** 
public class UIComponentEvent : MonoBehaviour
{

    public Button menuButton;//返回菜单按钮
    public Button quitButton;//退出游戏按钮
    public AudioClip buttonClip;//按钮音效
    public AudioClip chestlandClip;//宝箱落地音效
    public AudioClip openchestClip;//宝箱开启音效
    public AudioClip victoryClip;//游戏胜利音乐
    public AudioClip loseClip;//游戏失败音乐
    public Animator parentAni;//父物体动画器

    public void TextEvent()
    {
        if (GetComponent<Text>())
        {
            gameObject.SetActive(false);
        }

    }
    /// <summary>
    /// 退出面板
    /// </summary>
    public void quitRulePanel()
    {
        parentAni.SetTrigger("quit");
    }

    //加载菜单场景
    public void TurnToMenuScene()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(0);
    }


    public void QuitGame()
    {
        Application.Quit();
    }
    /// <summary>
    /// 播放游戏胜利音乐
    /// </summary>
    public void PlayVictoryAudio()
    {
        if (GameManager.Instance.audioSource.isPlaying)
        {
            GameManager.Instance.PlaySound(victoryClip, 0.4f);
        }
        else
        {
            GameManager.Instance.PlaySound(victoryClip, 0.4f);
        }
    }
    /// <summary>
    /// 播放游戏失败音乐
    /// </summary>
    public void PlayLoseAudio()
    {
        if (GameManager.Instance.audioSource.isPlaying)
        {
            GameManager.Instance.PlaySound(loseClip, 0.4f);
        }
        else
        {
            GameManager.Instance.PlaySound(loseClip, 0.4f);
        }
    }
    /// <summary>
    /// 播放宝箱落地音效
    /// </summary>
    public void PlayChestLandAudio()
    {
        GameManager.Instance.PlaySound(chestlandClip,0.5f);
    }
    /// <summary>
    /// 播放宝箱开启音效
    /// </summary>
    public void PlayOpenChestAudio()
    {
        GameManager.Instance.PlaySound(openchestClip,0.5f);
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

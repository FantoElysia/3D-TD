using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
//*****************************************
//创建人： Me 
//功能说明：游戏管理
//***************************************** 
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    
    public AudioSource audioSource;

    private void Awake()
    {
        if (Instance==null)
        {
            Instance = this;
           
        }
        else
        {
            Destroy(gameObject);
        }

        audioSource = GetComponent<AudioSource>();
        DontDestroyOnLoad(gameObject);  //不跟随场景切换销毁
    }



    /// <summary>
    /// 播放音乐
    /// </summary>
    /// <param name="audioclip">音乐片段</param>
    /// <param name="volume">音量</param>
    /// <param name="isloop">是否循环</param>
    public void PlayMusic(AudioClip audioclip,float volume,bool isloop)
    {
        if (audioSource==null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        else
        {
            audioSource.clip = audioclip;
            audioSource.volume = volume;
            if (isloop)
            {
                audioSource.loop = true;
            }
            else
            {
                audioSource.loop = false;
            }
            audioSource.Play();
        }
    }

    /// <summary>
    /// 播放音效
    /// </summary>
    /// <param name="clip"></param>
    public void PlaySound(AudioClip clip,float volume)
    {
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();

        }
        else
        {
            audioSource.PlayOneShot(clip, volume);
        }
    }

    /// <summary>
    /// 退出游戏
    /// </summary>
    public void QuitGame()
    {
        Application.Quit();
    }

}

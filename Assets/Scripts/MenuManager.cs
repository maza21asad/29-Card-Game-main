using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public static MenuManager instance;
    
    public GameObject[] subMenuPanel;
    public TrickWinData trickWinData;

    private void Awake()
    {
        instance = this;
    }

    public void OnClickPlayOfflineButton(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }

    public void OnClickSettingPanelButton(int subMenuIndex)
    {
        subMenuPanel[subMenuIndex].SetActive(true);
    }

    public void OnClickBackButton(int subMenuIndex)
    {
        subMenuPanel[subMenuIndex].SetActive(false);
    }

    // ── Difficulty Buttons ─────────────────────────────────────
    public void OnClickEasyMode(int sceneIndex)
    {
        trickWinData.difficulty = GameDifficulty.Easy;
        SceneManager.LoadScene(sceneIndex);
    }

    public void OnClickMediumMode(int sceneIndex)
    {
        trickWinData.difficulty = GameDifficulty.Medium;
        SceneManager.LoadScene(sceneIndex);
    }

    public void OnClickHardMode(int sceneIndex)
    {
        trickWinData.difficulty = GameDifficulty.Hard;
        SceneManager.LoadScene(sceneIndex);
    }

}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] GameObject pauseMenu;
    [SerializeField] RectTransform pausePanelRect;
    [SerializeField] float tweenDuration;

    public void pause()
    {
        pauseMenu.SetActive(true);
        pausePanelRect.localScale = Vector3.zero; // Start hidden
        PausePanelIntro();
    }

    public void resume()
    {
        PausePanelOutro();
    }

    void PausePanelIntro()
    {
        pausePanelRect.DOScale(Vector3.one, tweenDuration)
            .SetEase(Ease.OutBack)
            .OnComplete(() =>
            {
                Time.timeScale = 0f;
            });
    }

    void PausePanelOutro()
    {
        Time.timeScale = 1f; // Resume time before starting outro
        pausePanelRect.DOScale(Vector3.zero, tweenDuration)
            .SetEase(Ease.InBack)
            .OnComplete(() =>
            {
                pauseMenu.SetActive(false);
            });
    }
}




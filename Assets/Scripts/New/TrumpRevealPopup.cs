using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

// ============================================================
//  TrumpRevealPopup.cs
//  Attach to a Panel GameObject in your Canvas.
//  Shows a popup message when any player reveals trump.
//
//  Setup in Unity:
//  1. Create a Panel (Canvas child) — this is the popup
//  2. Add a Text child inside it for the message
//  3. Attach this script to the Panel
//  4. Assign the Text reference in Inspector
//  5. Set Panel scale to (0,0,0) in Inspector (hidden by default)
//  6. Assign this GameObject to GameManager.trumpRevealPopup
// ============================================================

public class TrumpRevealPopup : MonoBehaviour
{
    public static TrumpRevealPopup instance;

    [Header("UI")]
    public Text messageText;        // Text child inside the popup panel
    public float displayDuration = 3f; // How long popup stays visible

    private void Awake()
    {
        if (instance == null) instance = this;
        // Make sure popup is hidden at start
        transform.localScale = Vector3.zero;
    }

    /// <summary>
    /// Show the trump reveal popup.
    /// playerIndex: 0=East/P1, 1=South/P2, 2=West/P3, 3=North/P4
    /// trumpSuit: "Heart", "Spade", etc.
    /// </summary>
    public void Show(int playerIndex, string trumpSuit)
    {
        string seatName = playerIndex switch
        {
            0 => "East (Player 1)",
            1 => "South (Player 2)",
            2 => "West (Player 3)",
            3 => "North (Player 4)",
            _ => "Unknown"
        };

        string message = $"{seatName} checked the trump,\nand the trump is: {trumpSuit}";
        messageText.text = message;

        // Stop any running hide coroutine
        StopAllCoroutines();

        // Animate in
        transform.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutBack).OnComplete(() =>
        {
            StartCoroutine(HideAfterDelay());
        });

        Debug.Log($"[TrumpPopup] {message}");
    }

    private IEnumerator HideAfterDelay()
    {
        yield return new WaitForSeconds(displayDuration);
        Hide();
    }

    public void Hide()
    {
        transform.DOScale(Vector3.zero, 0.25f).SetEase(Ease.InBack);
    }
}
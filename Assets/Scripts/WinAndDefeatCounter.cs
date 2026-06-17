using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Debug = UnityEngine.Debug;



[Serializable]
public struct WhichTeamWinOrDefeats
{
    public YourTeam_WinAndDefeatPosAndRot yourTeam_winAndDefeat_PosAndRots;
    public OpponentTeam_WinAndDefeatPosAndRot opponentTeam_winAndDefeat_PosAndRots;
   
}


[Serializable]
public struct YourTeam_WinAndDefeatPosAndRots
{
    public List<Vector3> winPos;
    public List<Vector3> winRot;
    public List<Vector3> defeatPos;
    public List<Vector3> defeatRot;
    public GameObject winExposerSixNumberCard, winOrDefeatExposerBackCard;
    public int winExposerIndexAs_WinCount;
    public GameObject defeatExposerSixNumberCard;
    public int defeatExposerIndexAs_DefeatCount;
    public bool isYourTeamWin, isYourTeamDefeat;
}


[Serializable]
public struct OpponentTeam_WinAndDefeatPosAndRots
{
    public List<Vector3> winPos;
    public List<Vector3> winRot;
    public List<Vector3> defeatPos;
    public List<Vector3> defeatRot;
    public GameObject winExposerSixNumberCard , winOrDefeatExposerBackCard;
    public int winExposerIndexAs_WinCount;
    public GameObject defeatExposerSixNumberCard;
    public int defeatExposerIndexAs_DefeatCount;
    public bool isOpponentTeamWin, isOpponentTeamDefeat;
}


public enum WhichTeamWinOrDefeat_Enum
{
    Your_Team, Opponent_Team
}



public class WinAndDefeatCounter : MonoBehaviour
{
    public static WinAndDefeatCounter instance;
    
   public WhichTeamWinOrDefeat whichTeamWinOrDefeat;

   public WhichTeamWinOrDefeat_Enum whichTeamWinOrDefeat_enum;

   
    public float exposerDelay = 0.2f;
  
    public Vector3 exposerPopScale = new Vector3(1.2f, 1.2f, 1);
    
    public float exposerTweenTime = 0.35f;

    public GameObject winExposerSixNumberCardForPlayer, winExposerSixNumberCardForOpponent, winOrDefeatExposerBackCardForPlayer, winOrDefeatExposerBackCardForOpponent;

    public GameObject defeatExposerSixNumberCardForPlayer, defeatExposerSixNumberCardForOpponent;

    public bool hasProcessedRoundResult = false;

    public GameObject gameRoundWinPanel;


    private void Awake()
    {
        instance = this;

        if (whichTeamWinOrDefeat.yourTeam_winAndDefeat_PosAndRots.winPos == null)
            whichTeamWinOrDefeat.yourTeam_winAndDefeat_PosAndRots.winPos = new List<Vector3>();
        if (whichTeamWinOrDefeat.yourTeam_winAndDefeat_PosAndRots.winRot == null)
            whichTeamWinOrDefeat.yourTeam_winAndDefeat_PosAndRots.winRot = new List<Vector3>();
        if (whichTeamWinOrDefeat.opponentTeam_winAndDefeat_PosAndRots.winPos == null)
            whichTeamWinOrDefeat.opponentTeam_winAndDefeat_PosAndRots.winPos = new List<Vector3>();
        if (whichTeamWinOrDefeat.opponentTeam_winAndDefeat_PosAndRots.winRot == null)
            whichTeamWinOrDefeat.opponentTeam_winAndDefeat_PosAndRots.winRot = new List<Vector3>();


        winOrDefeatExposerBackCardForPlayer.transform.position =
            whichTeamWinOrDefeat.yourTeam_winAndDefeat_PosAndRots.winPos[whichTeamWinOrDefeat.yourTeam_winAndDefeat_PosAndRots.winExposerIndexAs_WinCount -1 ];
        winOrDefeatExposerBackCardForPlayer.transform.DORotate(
            whichTeamWinOrDefeat.yourTeam_winAndDefeat_PosAndRots.winRot[whichTeamWinOrDefeat.yourTeam_winAndDefeat_PosAndRots.winExposerIndexAs_WinCount - 1], 0.1f);


        winOrDefeatExposerBackCardForPlayer.transform.position =
           whichTeamWinOrDefeat.yourTeam_winAndDefeat_PosAndRots.defeatPos[whichTeamWinOrDefeat.yourTeam_winAndDefeat_PosAndRots.defeatExposerIndexAs_DefeatCount - 1];
        winOrDefeatExposerBackCardForPlayer.transform.DORotate(
            whichTeamWinOrDefeat.yourTeam_winAndDefeat_PosAndRots.defeatRot[whichTeamWinOrDefeat.yourTeam_winAndDefeat_PosAndRots.defeatExposerIndexAs_DefeatCount - 1], 0.1f);


        if (whichTeamWinOrDefeat.yourTeam_winAndDefeat_PosAndRots.winExposerIndexAs_WinCount > 0)
        {
            winExposerSixNumberCardForPlayer.SetActive(true);
            defeatExposerSixNumberCardForPlayer.SetActive(false);
        }
        else if (whichTeamWinOrDefeat.yourTeam_winAndDefeat_PosAndRots.winExposerIndexAs_WinCount < 0)
        {
            winExposerSixNumberCardForPlayer.SetActive(false);
            defeatExposerSixNumberCardForPlayer.SetActive(true);
        }




        //////////

        winOrDefeatExposerBackCardForOpponent.transform.position =
            whichTeamWinOrDefeat.opponentTeam_winAndDefeat_PosAndRots.winPos[whichTeamWinOrDefeat.opponentTeam_winAndDefeat_PosAndRots.winExposerIndexAs_WinCount - 1];
        winOrDefeatExposerBackCardForOpponent.transform.DORotate(
            whichTeamWinOrDefeat.opponentTeam_winAndDefeat_PosAndRots.winRot[whichTeamWinOrDefeat.opponentTeam_winAndDefeat_PosAndRots.winExposerIndexAs_WinCount - 1], 0.1f);


        winOrDefeatExposerBackCardForOpponent.transform.position =
           whichTeamWinOrDefeat.opponentTeam_winAndDefeat_PosAndRots.defeatPos[whichTeamWinOrDefeat.opponentTeam_winAndDefeat_PosAndRots.defeatExposerIndexAs_DefeatCount - 1];
        winOrDefeatExposerBackCardForOpponent.transform.DORotate(
            whichTeamWinOrDefeat.opponentTeam_winAndDefeat_PosAndRots.defeatRot[whichTeamWinOrDefeat.opponentTeam_winAndDefeat_PosAndRots.defeatExposerIndexAs_DefeatCount - 1], 0.1f);



        if (whichTeamWinOrDefeat.opponentTeam_winAndDefeat_PosAndRots.winExposerIndexAs_WinCount > 0)
        {
            winExposerSixNumberCardForPlayer.SetActive(true);
            defeatExposerSixNumberCardForPlayer.SetActive(false);
        }
        else if (whichTeamWinOrDefeat.opponentTeam_winAndDefeat_PosAndRots.winExposerIndexAs_WinCount < 0)
        {
            winExposerSixNumberCardForPlayer.SetActive(false);
            defeatExposerSixNumberCardForPlayer.SetActive(true);
        }
       


    }



    private void Update()
    {
        
        if (!hasProcessedRoundResult && TrickManager.instance != null && TrickManager.instance.trickCount == 8)
        {
            Debug.Log("Full Board Game End");
            OnRoundCompleteUsingManagers();
        }

    }

    public void OnRoundCompleteUsingManagers()
    {
        // Guard
        if (hasProcessedRoundResult) return;

        bool ourTeamGotBid = BiddingManager.instance != null && BiddingManager.instance.isOurTeamGetBid;
        bool theirTeamGotBid = BiddingManager.instance != null && BiddingManager.instance.isTheirTeamGetBid;
        int ourPoints = GameManager.instance != null ? GameManager.instance.ourPointValue : 0;
        int theirPoints = GameManager.instance != null ? GameManager.instance.theirPointValue : 0;
        int bidValue = BiddingManager.instance != null ? BiddingManager.instance.highestBid : 0;

        // Decide and call core method
        OnRoundComplete(ourTeamGotBid, theirTeamGotBid, ourPoints, theirPoints, bidValue);
    }

    public void OnRoundComplete(bool ourTeamGotBid, bool theirTeamGotBid, int ourPoints, int theirPoints, int bidValue)
    {
        if (hasProcessedRoundResult) return;
        hasProcessedRoundResult = true;

        // If neither team had the bid, nothing to evaluate
        if (!ourTeamGotBid && !theirTeamGotBid)
        {
            Debug.LogWarning("No team had the bid on round complete.");
            return;
        }

        // Evaluate result
        if (ourTeamGotBid)
        {
            if (ourPoints >= bidValue)
            {
                whichTeamWinOrDefeat.yourTeam_winAndDefeat_PosAndRots.winExposerIndexAs_WinCount++;
                whichTeamWinOrDefeat.yourTeam_winAndDefeat_PosAndRots.isYourTeamWin = true;
                Debug.Log("Our Team Winf");
                // trigger visual
                StartCoroutine(YourTeamWinFuncN(
                    whichTeamWinOrDefeat.yourTeam_winAndDefeat_PosAndRots.winExposerIndexAs_WinCount));
            }
            else
            {
                // our team failed their contract
                Debug.Log("Our Team Defeat");
                whichTeamWinOrDefeat.yourTeam_winAndDefeat_PosAndRots.isYourTeamDefeat = true;
                whichTeamWinOrDefeat.yourTeam_winAndDefeat_PosAndRots.defeatExposerIndexAs_DefeatCount++;
                StartCoroutine(YourTeamDefeatFuncN(whichTeamWinOrDefeat.yourTeam_winAndDefeat_PosAndRots.defeatExposerIndexAs_DefeatCount));
            }
        }
        else if (theirTeamGotBid)
        {
            if (theirPoints >= bidValue)
            {
                whichTeamWinOrDefeat.opponentTeam_winAndDefeat_PosAndRots.winExposerIndexAs_WinCount++;
                whichTeamWinOrDefeat.opponentTeam_winAndDefeat_PosAndRots.isOpponentTeamWin = true;
                Debug.Log("Their Team Winf");
                StartCoroutine(TheirTeamWinFuncN(whichTeamWinOrDefeat.opponentTeam_winAndDefeat_PosAndRots.winExposerIndexAs_WinCount));
            }
            else
            {
                Debug.Log("Their Team Defeat");
                whichTeamWinOrDefeat.opponentTeam_winAndDefeat_PosAndRots.isOpponentTeamDefeat = true;
                whichTeamWinOrDefeat.opponentTeam_winAndDefeat_PosAndRots.defeatExposerIndexAs_DefeatCount++;
                StartCoroutine(TheirTeamDefeatFuncN(
                    whichTeamWinOrDefeat.opponentTeam_winAndDefeat_PosAndRots.defeatExposerIndexAs_DefeatCount));
            }
        }

    }

    private IEnumerator YourTeamWinFuncN(int winValue)
    {
        yield return new WaitForSeconds(exposerDelay);

        var data = whichTeamWinOrDefeat.yourTeam_winAndDefeat_PosAndRots;
        if (winValue <= 0 || data.winPos == null || winValue > data.winPos.Count)
        {
            Debug.LogWarning("Invalid winValue or no win positions configured for YourTeam.");
            yield break;
        }

        // activate exposer if assigned

        if (winExposerSixNumberCardForPlayer != null )
        {
            winExposerSixNumberCardForPlayer.SetActive(true);
            defeatExposerSixNumberCardForPlayer.SetActive(false);
        }

        // move and rotate the back-card to the correct slot
        if (winOrDefeatExposerBackCardForPlayer != null )
        {
            Transform t = winOrDefeatExposerBackCardForPlayer.transform;
            Vector3 targetPos = data.winPos[winValue - 1];
            Vector3 targetRot = data.winRot[winValue - 1];

            // animate with DOTween if available
            t.DOMove(targetPos, exposerTweenTime).SetEase(Ease.OutSine);
            t.DORotate(targetRot, exposerTweenTime).SetEase(Ease.OutSine);

            // pop animation for the exposerSixNumberCard
            if (winExposerSixNumberCardForPlayer != null)
            {
                winExposerSixNumberCardForPlayer.transform.localScale = Vector3.one;
                winExposerSixNumberCardForPlayer.transform.DOScale(exposerPopScale, exposerTweenTime)
                    .SetLoops(2, LoopType.Yoyo).OnComplete(() =>
                    {
                        gameRoundWinPanel.transform.DOScale(Vector3.one, exposerTweenTime).SetEase(Ease.InSine).OnComplete(() =>
                        {
                            GameManager.instance.topBidderText.text = BiddingManager.instance.showTrumpResultText.text + " And Win !";
                            GameManager.instance.topBidShownTextInGameWinPanel.text = BiddingManager.instance.showTargetPoint.text;
                            GameManager.instance.ourPointShownText.text = GameManager.instance.ourPointText.text;
                            GameManager.instance.theirPointShownText.text = GameManager.instance.theirPointText.text;
                        });
                    });
            }
        }
    }

    private IEnumerator TheirTeamWinFuncN(int winValue)
    {
        yield return new WaitForSeconds(exposerDelay);

        var data = whichTeamWinOrDefeat.opponentTeam_winAndDefeat_PosAndRots;
        if (winValue <= 0 || data.winPos == null || winValue > data.winPos.Count)
        {
            Debug.LogWarning("Invalid winValue or no win positions configured for OpponentTeam.");
            yield break;
        }

        if (winExposerSixNumberCardForOpponent != null )
        {
            winExposerSixNumberCardForOpponent.SetActive(true);
            defeatExposerSixNumberCardForOpponent.SetActive(false);
        }
            

        if (winOrDefeatExposerBackCardForOpponent != null )
        {
            Transform t = winOrDefeatExposerBackCardForPlayer.transform;
            Vector3 targetPos = data.winPos[winValue - 1];
            Vector3 targetRot = data.winRot[winValue - 1];

            t.DOMove(targetPos, exposerTweenTime).SetEase(Ease.OutSine);
            t.DORotate(targetRot, exposerTweenTime).SetEase(Ease.OutSine);

            if (winExposerSixNumberCardForOpponent != null)
            {
                winExposerSixNumberCardForOpponent.transform.localScale = Vector3.one;
                winExposerSixNumberCardForOpponent.transform.DOScale(exposerPopScale, exposerTweenTime)
                    .SetLoops(2, LoopType.Yoyo).OnComplete(() =>
                    {
                        gameRoundWinPanel.transform.DOScale(Vector3.one, exposerTweenTime).SetEase(Ease.InSine).OnComplete(() =>
                        {
                            GameManager.instance.topBidderText.text = BiddingManager.instance.showTrumpResultText.text + " And Win !";
                            GameManager.instance.topBidShownTextInGameWinPanel.text = BiddingManager.instance.showTargetPoint.text;
                            GameManager.instance.ourPointShownText.text = GameManager.instance.ourPointText.text;
                            GameManager.instance.theirPointShownText.text = GameManager.instance.theirPointText.text;
                        });
                    });
            }
        }
    }

    private IEnumerator YourTeamDefeatFuncN(int defeatValue)
    {
        yield return new WaitForSeconds(exposerDelay);

        var data = whichTeamWinOrDefeat.yourTeam_winAndDefeat_PosAndRots;
        if (defeatValue <= 0 || data.defeatPos == null || defeatValue > data.defeatPos.Count)
        {
            Debug.LogWarning("Invalid defeatValue or no defeat positions configured for YourTeam.");
            yield break;
        }

        if (defeatExposerSixNumberCardForPlayer != null )
        {
            defeatExposerSixNumberCardForPlayer.SetActive(true);
            winExposerSixNumberCardForPlayer.SetActive(false);
        }
            

        if (winOrDefeatExposerBackCardForPlayer != null)
        {
            Transform t = winOrDefeatExposerBackCardForPlayer.transform;
            Vector3 targetPos = data.defeatPos[defeatValue - 1];
            Vector3 targetRot = data.defeatRot[defeatValue - 1];

            t.DOMove(targetPos, exposerTweenTime).SetEase(Ease.OutSine);
            t.DORotate(targetRot, exposerTweenTime).SetEase(Ease.OutSine);

            if (defeatExposerSixNumberCardForPlayer != null)
            {
                defeatExposerSixNumberCardForPlayer.transform.localScale = Vector3.one;
                defeatExposerSixNumberCardForPlayer.transform.DOScale(exposerPopScale, exposerTweenTime)
                    .SetLoops(2, LoopType.Yoyo).OnComplete(() =>
                    {
                        gameRoundWinPanel.transform.DOScale(Vector3.one, exposerTweenTime).SetEase(Ease.InSine).OnComplete(() =>
                        {
                            GameManager.instance.topBidderText.text = BiddingManager.instance.showTrumpResultText.text + " And Defeated !";
                            GameManager.instance.topBidShownTextInGameWinPanel.text = BiddingManager.instance.showTargetPoint.text;
                            GameManager.instance.ourPointShownText.text = GameManager.instance.ourPointText.text;
                            GameManager.instance.theirPointShownText.text = GameManager.instance.theirPointText.text;
                        });
                    });
            }
        }
    }

    private IEnumerator TheirTeamDefeatFuncN(int defeatValue)
    {
        yield return new WaitForSeconds(exposerDelay);

        var data = whichTeamWinOrDefeat.opponentTeam_winAndDefeat_PosAndRots;
        if (defeatValue <= 0 || data.defeatPos == null || defeatValue > data.defeatPos.Count)
        {
            Debug.LogWarning("Invalid defeatValue or no defeat positions configured for OpponentTeam.");
            yield break;
        }

        if (defeatExposerSixNumberCardForOpponent != null && defeatExposerSixNumberCardForOpponent)
        {
            defeatExposerSixNumberCardForOpponent.SetActive(true);
            winExposerSixNumberCardForOpponent.SetActive(false);
        }

        if (winOrDefeatExposerBackCardForOpponent != null )
        {
            Transform t = winOrDefeatExposerBackCardForOpponent.transform;
            Vector3 targetPos = data.defeatPos[defeatValue - 1];
            Vector3 targetRot = data.defeatRot[defeatValue - 1];

            t.DOMove(targetPos, exposerTweenTime).SetEase(Ease.OutSine);
            t.DORotate(targetRot, exposerTweenTime).SetEase(Ease.OutSine);

            if (defeatExposerSixNumberCardForOpponent != null )
            {
                defeatExposerSixNumberCardForOpponent.transform.localScale = Vector3.one;
                defeatExposerSixNumberCardForOpponent.transform.DOScale(exposerPopScale, exposerTweenTime)
                    .SetLoops(2, LoopType.Yoyo).OnComplete(() =>
                    {
                        gameRoundWinPanel.transform.DOScale(Vector3.one, exposerTweenTime).SetEase(Ease.InSine).OnComplete(() =>
                        {
                            GameManager.instance.topBidderText.text = BiddingManager.instance.showTrumpResultText.text + " And Defeated !";
                            GameManager.instance.topBidShownTextInGameWinPanel.text = BiddingManager.instance.showTargetPoint.text;
                            GameManager.instance.ourPointShownText.text = GameManager.instance.ourPointText.text;
                            GameManager.instance.theirPointShownText.text = GameManager.instance.theirPointText.text;
                        });
                    });
            }
        }
    }

   
    public void ResetRoundState()
    {
        hasProcessedRoundResult = false;

        whichTeamWinOrDefeat.yourTeam_winAndDefeat_PosAndRots.isYourTeamWin = false;
        whichTeamWinOrDefeat.yourTeam_winAndDefeat_PosAndRots.isYourTeamDefeat = false;
        whichTeamWinOrDefeat.opponentTeam_winAndDefeat_PosAndRots.isOpponentTeamWin = false;
        whichTeamWinOrDefeat.opponentTeam_winAndDefeat_PosAndRots.isOpponentTeamDefeat = false;

        if (winExposerSixNumberCardForPlayer != null)
            winExposerSixNumberCardForPlayer.SetActive(false);
        if (winExposerSixNumberCardForOpponent != null)
            winExposerSixNumberCardForOpponent.SetActive(false);
        if (defeatExposerSixNumberCardForPlayer != null)
            defeatExposerSixNumberCardForPlayer.SetActive(false);
        if (defeatExposerSixNumberCardForOpponent != null)
            defeatExposerSixNumberCardForOpponent.SetActive(false);
    }

    public void ResetAllCounters()
    {
        whichTeamWinOrDefeat.yourTeam_winAndDefeat_PosAndRots.winExposerIndexAs_WinCount = 0;
        whichTeamWinOrDefeat.opponentTeam_winAndDefeat_PosAndRots.winExposerIndexAs_WinCount = 0;
        whichTeamWinOrDefeat.yourTeam_winAndDefeat_PosAndRots.defeatExposerIndexAs_DefeatCount = 0;
        whichTeamWinOrDefeat.opponentTeam_winAndDefeat_PosAndRots.defeatExposerIndexAs_DefeatCount = 0;

        ResetRoundState();
    }



    //public void OnClickNewRoundButton()
    //{
    //    ResetRoundState();
    //    SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    //}
    public void OnClickNewRoundButton()
    {
        // Check if game is over (6 wins or 6 defeats)
        int ourWins = whichTeamWinOrDefeat.yourTeam_winAndDefeat_PosAndRots.winExposerIndexAs_WinCount;
        int theirWins = whichTeamWinOrDefeat.opponentTeam_winAndDefeat_PosAndRots.winExposerIndexAs_WinCount;
        int ourDefeats = whichTeamWinOrDefeat.yourTeam_winAndDefeat_PosAndRots.defeatExposerIndexAs_DefeatCount;
        int theirDefeats = whichTeamWinOrDefeat.opponentTeam_winAndDefeat_PosAndRots.defeatExposerIndexAs_DefeatCount;

        if (ourWins >= 6 || theirWins >= 6 || ourDefeats >= 6 || theirDefeats >= 6)
        {
            // Game over — reset everything and go to main menu or restart
            ResetAllCounters();
            if (GameManager.instance != null)
                GameManager.instance.trickWinData.ResetForNewGame();
            SceneManager.LoadScene(0); // Load main menu (scene 0)
            return;
        }

        // Rotate dealer clockwise for next round
        if (GameManager.instance != null)
        {
            var twd = GameManager.instance.trickWinData;
            twd.dealerPlayerIndex = (twd.dealerPlayerIndex + 1) % 4;
            Debug.Log($"[Round] New dealer: P{twd.dealerPlayerIndex + 1}. " +
                      $"First bidder next round: P{(twd.dealerPlayerIndex + 1) % 4 + 1}");
        }

        ResetRoundState();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

}

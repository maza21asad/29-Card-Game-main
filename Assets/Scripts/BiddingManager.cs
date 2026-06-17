using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// ============================================================
//  BiddingManager.cs  —  29 Card Game
//
//  BIDDING RULES (final):
//
//  - P1 bids first (16+)
//  - Then P2 must respond: bid STRICTLY HIGHER or pass
//  - Then back to P1: if P1 made the last bid → can MATCH or raise
//                     if someone else made it  → must STRICTLY HIGHER
//  - This continues P1↔P2 until one passes
//  - Then P3 enters (faces whoever is still in)
//  - Then P4 enters
//  - THE RULE: whoever made the current highest bid can MATCH it
//              everyone else must go strictly higher
//  - Last player standing wins → sets trump
// ============================================================

public class BiddingManager : MonoBehaviour
{
    public static BiddingManager instance;

    [Header("Player Controllers")]
    public PlayerController1 playerController1;
    public AIPlayer          playerController2;
    public AIPlayer          playerController3;
    public AIPlayer          playerController4;

    [Header("Bidding State")]
    public int  highestBid      = 15;
    public int  minBidValue     = 16;
    public int  maxBidValue     = 28;
    public int  topBidValue;
    public int  playerThatWinBid;
    public int  winnerBidValue;

    // The FIRST CALLER in the current pair — only they can match
    private int firstCaller = -1;

    // Current active pair: [0] = player A, [1] = player B
    // They go back and forth until one passes
    private int activeA = -1; // the one who just bid
    private int activeB = -1; // the one who must respond

    // Queue of players waiting to enter
    private Queue<int> waitingQueue = new Queue<int>();

    // Guard
    private bool biddingStarted = false;

    // Difficulty — read from TrickWinData on StartBidding
    private GameDifficulty difficulty = GameDifficulty.Medium;

    [Header("Team Flags")]
    public bool isOurTeamGetBid;
    public bool isTheirTeamGetBid;

    [Header("Trump Flags")]
    public bool isItPlayerTrumpTurn;
    public bool isEastSetTrump, isSouthSetTrump, isWestSetTrump, isNorthSetTrump;
    public bool isPlayerRevealTrump;

    [Header("UI")]
    public Text       topBidValueText;
    public Text       showTrumpResultText;
    public Text       showTrumpResultText_AtRoundResultPanel;
    public Text       showTargetPoint;
    public Text       showTrumpType;
    public Text       showTrumpTypeAtRevealTrump;
    public GameObject showTrumpResultPanel;
    public List<GameObject> biddingButtons;
    public bool isPlayerBid;

    // ==========================================================

    private void Awake()
    {
        if (instance == null) instance = this;
    }

    public void StartBidding()
    {
        if (biddingStarted) return;
        biddingStarted = true;

        highestBid   = 15;
        firstCaller   = -1;
        isPlayerBid  = false;
        waitingQueue.Clear();

        int dealer      = GameManager.instance.trickWinData.dealerPlayerIndex;
        int firstBidder = (dealer + 1) % 4;

        // First bidder starts, everyone else waits in queue
        activeA = firstBidder;
        activeB = -1;

        // Fill queue with remaining players in order
        for (int i = 1; i <= 3; i++)
            waitingQueue.Enqueue((firstBidder + i) % 4);

        // Read difficulty from TrickWinData
        difficulty = GameManager.instance.trickWinData.difficulty;
        Debug.Log($"[Bidding] Started. P{activeA+1} bids first. Difficulty={difficulty}");

        // First bidder is the first caller
        firstCaller = activeA;
        // Ask first bidder
        AskPlayer(activeA);
    }

    // ==========================================================
    //  CORE: Ask a player to bid
    // ==========================================================

    private void AskPlayer(int playerIndex)
    {
        // What is the minimum this player can bid?
        // If they made the last bid → they can MATCH (same number)
        // Anyone else → must go strictly higher
        int minBid = (playerIndex == firstCaller) ? highestBid : highestBid + 1;

        Debug.Log($"[Bidding] Asking P{playerIndex+1} | " +
                  $"Highest={highestBid} by P{firstCaller+1} | " +
                  $"Min for P{playerIndex+1}={minBid}");

        if (playerIndex == 0)
        {
            isPlayerBid = false;
            UpdateHumanButtons();
            GameManager.instance.ShowBidPanel();
        }
        else
        {
            StartCoroutine(AITurn(playerIndex));
        }
    }

    // ==========================================================
    //  PLACE BID
    // ==========================================================

    public void OnClickBiddingButton(int bid)
    {
        if (isPlayerBid) return;
        if (activeA != 0 && activeB != 0) return;
        isPlayerBid = true;
        GameManager.instance.DisableBidPanel();
        PlaceBid(0, bid);
    }

    public void OnClickPassBidByPlayer01()
    {
        if (isPlayerBid) return;
        if (activeA != 0 && activeB != 0) return;
        isPlayerBid = true;
        GameManager.instance.DisableBidPanel();
        PlaceBid(0, 0);
    }

    public void PlaceBid(int playerIndex, int bidValue)
    {
        int minBid = (playerIndex == firstCaller) ? highestBid : highestBid + 1;

        // ── PASS ────────────────────────────────────────────────
        if (bidValue == 0 || bidValue < minBid)
        {
            SetBidText(playerIndex, "Pass");
            Debug.Log($"[Bidding] P{playerIndex+1} PASSED.");

            // The OTHER active player survives
            int survivor = (playerIndex == activeA) ? activeB : activeA;

            // Bring next player from queue to challenge the survivor
            if (waitingQueue.Count == 0)
            {
                // Nobody left — survivor wins
                firstCaller = (firstCaller == -1) ? survivor : firstCaller;
                EndBidding();
                return;
            }

            int next = waitingQueue.Dequeue();
            Debug.Log($"[Bidding] P{next+1} now challenges P{survivor+1}.");

            // Survivor is now the FIRST CALLER in this new pair
            // New challenger is SECOND CALLER — must strictly exceed
            activeA     = survivor;
            activeB     = next;
            firstCaller = survivor; // survivor called first, can match

            // Ask the new challenger (second caller — must exceed)
            AskPlayer(activeB);
            return;
        }

        // ── VALIDATE ────────────────────────────────────────────
        if (bidValue < minBid || bidValue > maxBidValue)
        {
            Debug.LogWarning($"[Bidding] P{playerIndex+1} bid {bidValue} invalid — forcing pass");
            PlaceBid(playerIndex, 0);
            return;
        }

        // ── ACCEPT BID ──────────────────────────────────────────
        highestBid  = bidValue;
        topBidValue = bidValue;
        SetBidText(playerIndex, bidValue.ToString());

        // firstCaller does NOT change on every bid
        // It only changes when a new pair starts (set in BringNextChallenger)
        // The first caller of the current pair can always match

        Debug.Log($"[Bidding] P{playerIndex+1} BIDS {bidValue}. " +
                  $"firstCaller=P{firstCaller+1} (can match).");

        // Ask the other active player to respond
        int other = (playerIndex == activeA) ? activeB : activeA;

        if (other == -1)
        {
            // No active opponent yet — bring first from queue
            if (waitingQueue.Count == 0) { EndBidding(); return; }
            other       = waitingQueue.Dequeue();
            activeB     = other;
            firstCaller = playerIndex; // playerIndex called first in this new pair
            Debug.Log($"[Bidding] P{other+1} enters as challenger.");
        }

        AskPlayer(other);
    }

    // ==========================================================
    //  AI
    // ==========================================================

    private IEnumerator AITurn(int playerIndex)
    {
        yield return new WaitForSeconds(1.2f);
        int handScore = EvaluateHandStrength(playerIndex);
        int bid       = DecideAIBid(playerIndex, handScore);
        PlaceBid(playerIndex, bid);
    }

    private int DecideAIBid(int playerIndex, int handScore)
    {
        int minBid = (playerIndex == firstCaller) ? highestBid : highestBid + 1;

        // ── EASY MODE ────────────────────────────────────────────
        // Only the first bidder of the round bids — everyone else passes
        if (difficulty == GameDifficulty.Easy && playerIndex != activeA)
        {
            Debug.Log($"[Bidding] Easy mode — P{playerIndex+1} passes");
            return 0;
        }

        // ── TEAMMATE CHECK ───────────────────────────────────────
        // If my teammate is the firstCaller (they are winning the bid),
        // I should pass — no need to compete against my own partner.
        // EXCEPTION: I can still bid if I have much stronger cards
        // and the current bid is low (teammate might lose later).
        bool teammateIsWinning = firstCaller != -1
                                 && firstCaller != playerIndex
                                 && IsTeammate(playerIndex, firstCaller);

        if (teammateIsWinning)
        {
            // Only bid over teammate if hand is very strong AND bid is still low
            if (handScore >= 22 && highestBid <= 17)
            {
                Debug.Log($"[Bidding] P{playerIndex+1} bids over teammate — very strong hand ({handScore})");
                // fall through to bid
            }
            else
            {
                Debug.Log($"[Bidding] P{playerIndex+1} passes — teammate P{firstCaller+1} is winning");
                return 0;
            }
        }

        // ── HAND TOO WEAK ────────────────────────────────────────
        if (handScore < 6) return 0;

        // ── BID CAP based on hand strength ───────────────────────
        // Hand score breakdown:
        // J=9, 9=6, A=3, 10=2 + suit bonuses
        // Max possible first 4 cards: J+9+A+10 = 20 + suit bonus 5 = 25
        // A very strong hand (2 Jacks) can score 18+5+5 = 28+
        int cap;
        if      (handScore >= 28) cap = 28;
        else if (handScore >= 24) cap = 26;
        else if (handScore >= 20) cap = 24;
        else if (handScore >= 16) cap = 22;
        else if (handScore >= 12) cap = 20;
        else if (handScore >= 8)  cap = 18;
        else if (handScore >= 6)  cap = 16;
        else return 0;

        // ── MEDIUM MODE CAP ──────────────────────────────────────
        // In medium mode AI never bids above 19
        if (difficulty == GameDifficulty.Medium)
            cap = Mathf.Min(cap, 19);

        // ── CAN'T AFFORD MINIMUM ─────────────────────────────────
        if (minBid > cap || minBid > maxBidValue)
        {
            Debug.Log($"[Bidding] P{playerIndex+1} passes — " +
                      $"need {minBid} but cap is {cap} (score={handScore})");
            return 0;
        }

        Debug.Log($"[Bidding] P{playerIndex+1} bids {minBid} " +
                  $"(score={handScore}, cap={cap})");
        return minBid;
    }

    public int EvaluateHandStrength(int playerIndex)
    {
        var hand = GetHand(playerIndex);
        if (hand == null || hand.Count == 0) return 0;

        int score = 0;
        var suitCount   = new Dictionary<CardGroup, int>();
        var suitHasJack = new Dictionary<CardGroup, bool>();

        foreach (var obj in hand)
        {
            var card = obj.GetComponent<CardSwipeController>();
            if (card == null) continue;

            switch (card.cardRank)
            {
                case CardRank.Jack: score += 9; break;
                case CardRank.Nine: score += 6; break;
                case CardRank.Ace:  score += 3; break;
                case CardRank.Ten:  score += 2; break;
            }

            if (!suitCount.ContainsKey(card.cardGroup))
            {
                suitCount[card.cardGroup]   = 0;
                suitHasJack[card.cardGroup] = false;
            }
            suitCount[card.cardGroup]++;
            if (card.cardRank == CardRank.Jack) suitHasJack[card.cardGroup] = true;
        }

        foreach (var suit in suitCount.Keys)
        {
            if (suitHasJack[suit] && suitCount[suit] >= 2) score += 5;
            else if (suitCount[suit] >= 3)                 score += 3;
        }

        return score;
    }

    // ==========================================================
    //  END BIDDING
    // ==========================================================

    private void EndBidding()
    {
        if (firstCaller == -1) firstCaller = 0;
        if (highestBid <= 15) highestBid = minBidValue;

        playerThatWinBid = firstCaller;
        winnerBidValue   = highestBid;
        topBidValue      = highestBid;

        Debug.Log($"[Bidding] WINNER: P{playerThatWinBid+1} with bid {winnerBidValue}");

        bool teamAWon = (playerThatWinBid == 0 || playerThatWinBid == 2);
        StartCoroutine(SetTeamFlag(teamAWon));
        HandleTrump(playerThatWinBid);
    }

    private IEnumerator SetTeamFlag(bool teamAWon)
    {
        yield return new WaitForSeconds(2f);
        isOurTeamGetBid   = teamAWon;
        isTheirTeamGetBid = !teamAWon;
    }

    private void HandleTrump(int winnerIndex)
    {
        string seat = SeatName(winnerIndex);
        if (topBidValueText != null)
            topBidValueText.text = $"{seat} : {topBidValue}";
        if (showTrumpResultText != null)
            showTrumpResultText.text = $"{seat} Set Trump...";
        if (showTrumpResultText_AtRoundResultPanel != null)
            showTrumpResultText_AtRoundResultPanel.text =
                winnerIndex == 0 ? $"{seat} Set Trump..." : "Hidden...";

        switch (winnerIndex)
        {
            case 0:
                isEastSetTrump      = true;
                isItPlayerTrumpTurn = true;
                GameManager.instance.ShowTrumpPanelFunc();
                StartCoroutine(WaitForTrump());
                break;
            case 1:
                isSouthSetTrump = true;
                playerController2.DecideTrumpFor29();
                StartCoroutine(WaitForTrump());
                break;
            case 2:
                isWestSetTrump = true;
                playerController3.DecideTrumpFor29();
                StartCoroutine(WaitForTrump());
                break;
            case 3:
                isNorthSetTrump = true;
                playerController4.DecideTrumpFor29();
                StartCoroutine(WaitForTrump());
                break;
        }
    }

    private IEnumerator WaitForTrump()
    {
        yield return new WaitForSeconds(2.5f);

        // Read trump from trumpText29 which was set by AI's DecideTrumpFor29()
        string t = (GameManager.instance.trumpText29 != null)
                   ? GameManager.instance.trumpText29.text.Trim() : "";

        if (string.IsNullOrEmpty(t) || t == "None")
        {
            Debug.LogWarning("[Trump] Trump text empty after AI decision — check DecideTrumpFor29()");
            ShowTrumpResult29();
            yield break; 
        }

        // Set trumpCardGroup from AI's chosen trump
        GameManager.instance.trumpCardGroup = t switch
        {
            "Spade"   => CardGroup.Spade,
            "Heart"   => CardGroup.Heart,
            "Diamond" => CardGroup.Diamond,
            "Club"    => CardGroup.Club,
            _         => CardGroup.None
        };

        Debug.Log($"[Trump] AI set trump: {GameManager.instance.trumpCardGroup}");
        ShowTrumpResult29();
    }

    public void ShowTrumpResult29()
    {
        if (showTrumpResultPanel == null) return;
        showTrumpResultPanel.transform
            .DOScale(Vector3.one, 0.5f).SetEase(Ease.InOutCubic)
            .OnComplete(() =>
            {
                if (showTargetPoint != null) showTargetPoint.text = topBidValue.ToString();
                if (showTrumpType   != null) showTrumpType.text   = GameManager.instance.trumpText29.text;
            });
    }

    public void OnClickConfirmButton()
    {
        if (showTrumpResultPanel == null) return;
        showTrumpResultPanel.transform
            .DOScale(Vector3.zero, 0.5f).SetEase(Ease.InOutCubic)
            .OnComplete(() =>
            {
                // Save the selected trump text
                string t = (showTrumpType != null) ? showTrumpType.text.Trim() : "";
                if (GameManager.instance.trumpText29 != null)
                    GameManager.instance.trumpText29.text = t;

                // Set trumpCardGroup from the confirmed trump selection
                GameManager.instance.trumpCardGroup = t switch
                {
                    "Spade"   => CardGroup.Spade,
                    "Heart"   => CardGroup.Heart,
                    "Diamond" => CardGroup.Diamond,
                    "Club"    => CardGroup.Club,
                    _         => CardGroup.Spade
                };

                Debug.Log($"[Trump] Confirmed: {GameManager.instance.trumpCardGroup}");

                HideBidTexts();
                StartCoroutine(DelayNextDeal());
            });
    }

    private IEnumerator DelayNextDeal()
    {
        yield return new WaitForSeconds(1f);
        GameManager.instance.FifthAndSixthAgainSeq();
    }

    public void OnClickAnotherGameRoundButton()
    {
        SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex);
    }

    // ==========================================================
    //  HUMAN BUTTONS
    // ==========================================================

    private void UpdateHumanButtons()
    {
        int minAllowed = (0 == firstCaller) ? highestBid : highestBid + 1;

        for (int i = 0; i < biddingButtons.Count; i++)
        {
            int  val   = minBidValue + i;
            bool on    = val >= minAllowed && val <= maxBidValue;
            var  btn   = biddingButtons[i].GetComponent<Button>();
            var  label = biddingButtons[i].GetComponentInChildren<Text>();
            if (btn   != null) btn.interactable = on;
            if (label != null) label.text        = val.ToString();
        }
    }

    // ==========================================================
    //  HELPERS
    // ==========================================================

    private bool IsTeammate(int a, int b) => a != b && (a % 2) == (b % 2);

    private string SeatName(int i) => i switch
    { 0 => "East", 1 => "South", 2 => "West", 3 => "North", _ => "?" };

    private List<GameObject> GetHand(int i) => i switch
    {
        0 => playerController1?.cardsOnHand,
        1 => playerController2?.cardsOnHand,
        2 => playerController3?.cardsOnHand,
        3 => playerController4?.cardsOnHand,
        _ => null
    };

    private void SetBidText(int playerIndex, string text)
    {
        switch (playerIndex)
        {
            case 1: playerController2?.ShowBidText(text); break;
            case 2: playerController3?.ShowBidText(text); break;
            case 3: playerController4?.ShowBidText(text); break;
        }
    }

    private void HideBidTexts()
    {
        if (playerController2?.bidText != null) playerController2.bidText.gameObject.SetActive(false);
        if (playerController3?.bidText != null) playerController3.bidText.gameObject.SetActive(false);
        if (playerController4?.bidText != null) playerController4.bidText.gameObject.SetActive(false);
    }
}

[System.Serializable]
public class PlayerData
{
    public bool isAI; public bool hasPassed; public int bidValue;
    public PlayerData(bool ai) { isAI = ai; }
}
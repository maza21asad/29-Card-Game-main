using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class AIPlayer : MonoBehaviour
{
    [Header("Setup")]
    [Tooltip("1 = South(P2), 2 = West(P3), 3 = North(P4)")]
    public int playerIndex = 1;

    [Header("Cards")]
    public List<GameObject> cardsOnHand = new List<GameObject>();
    public float cardMoveDuration = 0.5f;

    [Header("UI")]
    public Text bidText;

    [Header("Difficulty")]
    public AIDifficulty difficulty = AIDifficulty.Medium;

    [HideInInspector] public bool isBidPass;
    [HideInInspector] public bool isServedCard;
    [HideInInspector] public TrumpGroup chosenTrump;

    private bool IsTeammate(int other) => (playerIndex % 2) == (other % 2);

    // ==========================================================
    #region Bidding
    // ==========================================================

    public void ShowBidText(string text)
    {
        if (bidText != null)
            bidText.text = text;
    }

    #endregion

    // ==========================================================
    #region Trump Selection
    // ==========================================================

    public void DecideTrumpFor29()
    {
        CardGroup bestSuit = FindBestTrumpSuit();
        string suitName = bestSuit.ToString();
        GameManager.instance.trumpText29.text = suitName;

        GameManager.instance.clubSelectedCardSprite.SetActive(bestSuit == CardGroup.Club);
        GameManager.instance.spadeSelectedCardSprite.SetActive(bestSuit == CardGroup.Spade);
        GameManager.instance.diamondSelectedCardSprite.SetActive(bestSuit == CardGroup.Diamond);
        GameManager.instance.heartSelectedCardSprite.SetActive(bestSuit == CardGroup.Heart);

        if (GameManager.instance.jokerSelectedCardSprite != null)
            GameManager.instance.jokerSelectedCardSprite.SetActive(false);
        if (GameManager.instance.seventhSelectedCardSprite != null)
            GameManager.instance.seventhSelectedCardSprite.SetActive(false);

        Debug.Log($"[AI P{playerIndex + 1}] Chose trump: {suitName}");
    }

    private CardGroup FindBestTrumpSuit()
    {
        if (cardsOnHand == null || cardsOnHand.Count == 0)
            return CardGroup.Spade;

        var suitCardCount = new Dictionary<CardGroup, int>();
        var suitJackCount = new Dictionary<CardGroup, int>();
        var suitPointScore = new Dictionary<CardGroup, int>();

        foreach (CardGroup g in System.Enum.GetValues(typeof(CardGroup)))
        {
            if (g == CardGroup.None) continue;
            suitCardCount[g] = 0;
            suitJackCount[g] = 0;
            suitPointScore[g] = 0;
        }

        foreach (var obj in cardsOnHand)
        {
            var card = obj.GetComponent<CardSwipeController>();
            if (card == null) continue;
            if (card.cardGroup == CardGroup.None)
                CardEvaluator.AssignCardGroupAndRank(card);
            if (card.cardGroup == CardGroup.None) continue;

            CardGroup g = card.cardGroup;
            suitCardCount[g]++;
            switch (card.cardRank)
            {
                case CardRank.Jack: suitJackCount[g]++; suitPointScore[g] += 9; break;
                case CardRank.Nine: suitPointScore[g] += 6; break;
                case CardRank.Ace: suitPointScore[g] += 3; break;
                case CardRank.Ten: suitPointScore[g] += 2; break;
            }
        }

        var suitsWithJack = new List<CardGroup>();
        foreach (var g in suitJackCount.Keys)
            if (suitJackCount[g] > 0) suitsWithJack.Add(g);

        if (suitsWithJack.Count == 1)
        {
            Debug.Log($"[Trump] P{playerIndex + 1} picks {suitsWithJack[0]} — only Jack suit");
            return suitsWithJack[0];
        }

        if (suitsWithJack.Count >= 2)
        {
            CardGroup best = suitsWithJack[0];
            foreach (var g in suitsWithJack)
            {
                if (suitCardCount[g] > suitCardCount[best]) best = g;
                else if (suitCardCount[g] == suitCardCount[best]
                         && suitPointScore[g] > suitPointScore[best]) best = g;
            }

            bool allTied = true;
            foreach (var g in suitsWithJack)
                if (suitCardCount[g] != suitCardCount[suitsWithJack[0]]) { allTied = false; break; }

            if (allTied)
            {
                best = suitsWithJack[Random.Range(0, suitsWithJack.Count)];
                Debug.Log($"[Trump] P{playerIndex + 1} picks {best} — tied Jacks, random");
            }
            else
            {
                Debug.Log($"[Trump] P{playerIndex + 1} picks {best} — best Jack suit");
            }
            return best;
        }

        CardGroup bestSuit = CardGroup.Spade;
        int bestScore = -1;
        foreach (var g in suitPointScore.Keys)
        {
            if (g == CardGroup.None) continue;
            int totalScore = suitPointScore[g] + suitCardCount[g];
            if (totalScore > bestScore) { bestScore = totalScore; bestSuit = g; }
        }

        Debug.Log($"[Trump] P{playerIndex + 1} picks {bestSuit} — best points/count (no Jack)");
        return bestSuit;
    }

    #endregion

    // ==========================================================
    #region Card Playing
    // ==========================================================

    public void PlayTurn()
    {
        CardServingFunc(playerIndex);
    }

    public void CardServingFunc(int index)
    {
        if (isServedCard) return;
        if (cardsOnHand.Count == 0) return;

        CardSwipeController card = ChooseLegalCard();
        if (card == null) return;

        // Set lead suit IMMEDIATELY before animation
        // so other players can read it when deciding their card
        TrickManager.instance.SetLeadCardImmediately(card, playerIndex);

        cardsOnHand.Remove(card.gameObject);
        StoreServedCard(card.gameObject);
        AnimateCardToBoard(card);
    }

    private CardSwipeController ChooseLegalCard()
    {
        // ── Assign card groups first so comparisons work ────────
        foreach (var obj in cardsOnHand)
        {
            var c = obj.GetComponent<CardSwipeController>();
            if (c != null && c.cardGroup == CardGroup.None)
                CardEvaluator.AssignCardGroupAndRank(c);
        }

        CardGroup lead = TrickManager.instance.leadCardGroup;
        bool trickStarted = TrickManager.instance.isLeadSet;

        // ── Leading the trick ───────────────────────────────────
        if (!trickStarted)
            return ChooseLeadCard();

        // ── Must follow lead suit if possible ──────────────────
        var leadSuitCards = cardsOnHand
            .Select(c => c.GetComponent<CardSwipeController>())
            .Where(c => c != null && c.cardGroup == lead)
            .ToList();

        if (leadSuitCards.Count > 0)
        {
            Debug.Log($"[AI P{playerIndex + 1}] Has {lead} — following suit");
            return ChooseBestFromList(leadSuitCards, preferWinning: true);
        }

        // ── Cannot follow — reveal trump ────────────────────────
        GameManager.instance.RevealTrumpForAI(playerIndex);

        CardGroup trump = GameManager.instance.trumpCardGroup;
        var trumpCards = cardsOnHand
            .Select(c => c.GetComponent<CardSwipeController>())
            .Where(c => c != null && c.cardGroup == trump)
            .ToList();

        if (trump != CardGroup.None && trumpCards.Count > 0)
        {
            var bestTrump = ChooseBestFromList(trumpCards, preferWinning: true);
            bestTrump.isItTrumpCardGroup = true;
            bestTrump.isItTrumpCard = true;
            Debug.Log($"[AI P{playerIndex + 1}] No {lead} — plays trump {bestTrump.cardRank} of {bestTrump.cardGroup}");
            return bestTrump;
        }

        // ── No trump — play lowest card ─────────────────────────
        Debug.Log($"[AI P{playerIndex + 1}] No {lead} and no trump — plays lowest card");
        return ChooseLowestCard();
    }

    private CardSwipeController ChooseLeadCard()
    {
        var powerCards = cardsOnHand
            .Select(c => c.GetComponent<CardSwipeController>())
            .Where(c => c != null && (c.cardRank == CardRank.Jack || c.cardRank == CardRank.Nine))
            .ToList();

        if (powerCards.Count > 0)
            return powerCards[Random.Range(0, powerCards.Count)];

        return cardsOnHand[Random.Range(0, cardsOnHand.Count)]
            .GetComponent<CardSwipeController>();
    }

    private CardSwipeController ChooseBestFromList(List<CardSwipeController> cards, bool preferWinning)
    {
        if (!preferWinning)
            return cards[Random.Range(0, cards.Count)];
        return cards.OrderByDescending(c => (int)c.cardRank).First();
    }

    private CardSwipeController ChooseLowestCard()
    {
        return cardsOnHand
            .Select(c => c.GetComponent<CardSwipeController>())
            .Where(c => c != null)
            .OrderBy(c => (int)c.cardRank)
            .First();
    }

    #endregion

    // ==========================================================
    #region Card Animation
    // ==========================================================

    private void AnimateCardToBoard(CardSwipeController card)
    {
        Transform target = GameManager.instance.boardMidPoints[playerIndex];
        Vector3 finalRotation = target.rotation.eulerAngles;

        card.transform.DOScale(Vector3.one * 0.5f, 0.15f).SetEase(Ease.OutSine);
        card.transform.DOMove(target.position, cardMoveDuration).SetEase(Ease.OutQuad);
        card.transform.DORotate(new Vector3(0, 0, 45), 0.25f)
            .SetEase(Ease.OutQuad)
            .OnComplete(() =>
            {
                card.transform.DOScale(Vector3.one * 0.75f, 0.15f).SetEase(Ease.OutSine);
                card.transform.DORotate(finalRotation, 0.25f)
                    .SetEase(Ease.InQuad)
                    .OnComplete(() =>
                    {
                        CardEvaluator.AssignCardGroupAndRank(card);
                        CardEvaluator.EvaluateCardValue(
                            card,
                            $"Player{playerIndex + 1}",
                            GameManager.instance.trumpCardGroup);

                        TrickManager.instance.AddCardToTrick(card, playerIndex);
                        isServedCard = true;
                        TrickManager.instance.isPlayerServedCard = true;
                    });
            });
    }

    private void StoreServedCard(GameObject cardObj)
    {
        switch (playerIndex)
        {
            case 1: GameManager.instance.selectedAndServedSecondPlayer = cardObj; break;
            case 2: GameManager.instance.selectedAndServedThirdPlayer = cardObj; break;
            case 3: GameManager.instance.selectedAndServedFourthPlayer = cardObj; break;
        }
    }

    #endregion

    // ==========================================================
    #region Reset
    // ==========================================================

    public void ResetForNewTrick()
    {
        isServedCard = false;
    }

    #endregion
}

public enum AIDifficulty { Easy, Medium, Hard }
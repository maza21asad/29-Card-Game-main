//using DG.Tweening;
//using System;
//using System.Collections;
//using System.Collections.Generic;
//using System.Linq;
//using UnityEngine;
//using UnityEngine.UI;
//using Random = UnityEngine.Random;

//public class AiPlayerThreeController : MonoBehaviour
//{
//    public static event Action OnPlayerThreeServeCard;
//    public List<GameObject> cardsOnHand;
//    public float durationTime;
//    public int randomThirdPlayerCard, playerIndex;

//    public Text bidText;
//    public bool isDealer, isPlayer3ServedCard;
//    public bool isBidPass;

//    public TrumpGroup westPlayerTrump;


//    private void OnEnable()
//    {
//        PlayerTurnSystem.OnWhoosePlayerTurn += PlayerAsDealerTurn;
//    }

//    private void OnDisable()
//    {
//        PlayerTurnSystem.OnWhoosePlayerTurn -= PlayerAsDealerTurn;
//    }

//    private void PlayerAsDealerTurn(WhoosePlayerTurn playerTurn)
//    {
//        if(playerTurn == WhoosePlayerTurn.Player3 && PlayerTurnSystem.instance.isthirdAiplayerAreDealer && !TrickManager.instance.isTrickWinned)
//        {
//            CardServingFunc(2);
//        }
//    }

//    private void Update()
//    {
//        if (PlayerTurnSystem.instance.is3rdPlayerTurn && !PlayerTurnSystem.instance.isthirdAiplayerAreDealer && !TrickManager.instance.isPlayer3ServedCard
//            && !TrickManager.instance.isTrickWinned)
//        {
//            //CardServingFunc(2);
//            TrickManager.instance.isPlayer3ServedCard = true;
//        }
//    }

//    //============== Added Newly for Bidding System ==============
//    //public int GetTotalPoints(List<GameObject> cardsOnHand)
//    //{
//    //    int totalPoints = 0;
//    //    foreach (var card in cardsOnHand)
//    //    {
//    //        totalPoints += ConvertCardValue(card.GetComponent<CardSwipeController>().cardNumber);
//    //    }
//    //    return totalPoints;
//    //}

//    //public int GetTotalPoints(List<GameObject> cardsOnHand)
//    //{
//    //    int totalPoints = 0;
//    //    foreach (var card in cardsOnHand)
//    //    {
//    //        totalPoints += GameManager.instance.ConvertCardValue(card.GetComponent<CardSwipeController>().playerCardNumber);
//    //    }
//    //    return totalPoints;
//    //}

//    //public void BidDecidingFunc(int playerIndex)
//    //{
//    //    int highestBid = BiddingManager.instance.highestBid;
//    //    int minBid = Mathf.Max(highestBid + 1, 16); // Min bid is at least one higher than the current highest bid
//    //    int maxBid = Mathf.Min(minBid + 2, 28); // Max bid is limited by the rules

//    //    // Get the AI player's total points
//    //    int aiPoints = GetTotalPoints(cardsOnHand);

//    //    int bid = 0;

//    //    // If Player 3 has enough points to continue, they should either bid higher or pass
//    //    if (playerIndex == 2 && highestBid > 0)
//    //    {
//    //        if (aiPoints >= highestBid)
//    //        {
//    //            bid = Mathf.Max(highestBid + 1, aiPoints); // If they have enough points, raise the bid
//    //            BiddingManager.instance.PlaceBid(playerIndex, bid);
//    //            bidText.text = bid.ToString();
//    //            isBidPass = false;
//    //        }
//    //        else
//    //        {
//    //            BiddingManager.instance.PlaceBid(playerIndex, 0); // Pass
//    //            bidText.text = "Pass";
//    //            isBidPass = true;
//    //        }
//    //        return;
//    //    }

//    //    // If AI's total points are lower than the minimum bid, it passes
//    //    if (aiPoints < minBid)
//    //    {
//    //        BiddingManager.instance.PlaceBid(playerIndex, 0); // Pass
//    //        bidText.text = "Pass";
//    //        isBidPass = true;
//    //        return;
//    //    }

//    //    // AI places a bid based on their points and the current highest bid
//    //    bid = Random.Range(minBid, Mathf.Min(maxBid, aiPoints) + 1);

//    //    if (aiPoints >= highestBid)
//    //    {
//    //        bid = Mathf.Max(bid, highestBid + 1); // Outbid the current bid if AI has more points
//    //        BiddingManager.instance.PlaceBid(playerIndex, bid);
//    //        bidText.text = bid.ToString();
//    //        isBidPass = false;
//    //    }
//    //    else
//    //    {
//    //        BiddingManager.instance.PlaceBid(playerIndex, 0); // Pass
//    //        bidText.text = "Pass";
//    //        isBidPass = true;
//    //    }

//    //    Debug.Log("AI " + playerIndex + " deciding bid with points: " + aiPoints);
//    //}



//    //==================================================================================================================

//    //public void BidDecidingFunc(int playerIndex)
//    //{
//    //    int highestBid = BiddingManager.instance.highestBid;
//    //    int minBid = Mathf.Max(highestBid + 1, 16); // Min bid is at least one higher than the current highest bid
//    //    int maxBid = Mathf.Min(minBid + 2, 28); // Max bid is limited by the rules

//    //    // Get the AI player's total points
//    //    int aiPoints = GetTotalPoints(cardsOnHand);

//    //    // If the AI's total points are lower than the minimum bid, it passes
//    //    if (aiPoints < minBid)
//    //    {
//    //        BiddingManager.instance.PlaceBid(playerIndex, 0); // Pass
//    //        bidText.text = "Pass";
//    //        isBidPass = true;
//    //        return;
//    //    }

//    //    // AI has enough points to place a bid
//    //    // The AI can bid higher than the current highest bid, but not more than maxBid
//    //    int bid = Random.Range(minBid, Mathf.Min(maxBid, aiPoints) + 1);

//    //    // If AI has enough points to outbid the highest bid, it will bid higher
//    //    if (aiPoints >= highestBid)
//    //    {
//    //        bid = Mathf.Max(bid, highestBid + 1);
//    //        BiddingManager.instance.PlaceBid(playerIndex, bid);
//    //        bidText.text = bid.ToString();
//    //        isBidPass = false;
//    //    }
//    //    else
//    //    {
//    //        // AI passes if it can't meet the bid
//    //        BiddingManager.instance.PlaceBid(playerIndex, 0); // Pass
//    //        bidText.text = "Pass";
//    //        isBidPass = true;
//    //    }

//    //    Debug.Log("AI " + playerIndex + " deciding bid with points: " + aiPoints);
//    //}

//    //==================================================================================================================

//    public void BidDecidingFunc(int index)
//    {
//        int highestBid = BiddingManager.instance.highestBid;

//        int minBid = Mathf.Max(highestBid + 1, 16);
//        int maxBid = Mathf.Min(minBid + 2, 28);

//        int roll = Random.Range(0, 100);


//        if (highestBid >= 26 && roll < 70)
//        {
//            BiddingManager.instance.PlaceBid(index, 0);
//            bidText.text = "Pass";
//            isBidPass = true;
//            return;
//        }


//        if (minBid > 18)
//        {
//            BiddingManager.instance.PlaceBid(index, 0);
//            bidText.text = "Pass";
//            isBidPass = true;
//            return;
//        }

//        int bid = Random.Range(minBid, maxBid + 1);

//        BiddingManager.instance.PlaceBid(index, bid);
//        bidText.text = bid.ToString();
//        isBidPass = false;

//        Debug.Log("AI " + index + " deciding bid");
//    }



//    public void DecideTrumpFor29() /// player er kache koyta power card ache , jack , nine , A eisob card gula boro rank er card 
//    {
//        //int trumpRange = Random.Range(0, 5);
//        int trumpRange = Random.Range(0, 4);

//        if (trumpRange == 0)
//        {
//            westPlayerTrump = TrumpGroup.Spade;
//            GameManager.instance.trumpText29.text = "Spade";

//            GameManager.instance.clubSelectedCardSprite.SetActive(false);
//            GameManager.instance.spadeSelectedCardSprite.SetActive(true);
//            GameManager.instance.diamondSelectedCardSprite.SetActive(false);
//            GameManager.instance.heartSelectedCardSprite.SetActive(false);
//            GameManager.instance.jokerSelectedCardSprite.SetActive(false);
//            GameManager.instance.seventhSelectedCardSprite.SetActive(false);
//        }
//        else if (trumpRange == 1)
//        {
//            westPlayerTrump = TrumpGroup.Club;
//            GameManager.instance.trumpText29.text = "Club";

//            GameManager.instance.clubSelectedCardSprite.SetActive(true);
//            GameManager.instance.spadeSelectedCardSprite.SetActive(false);
//            GameManager.instance.diamondSelectedCardSprite.SetActive(false);
//            GameManager.instance.heartSelectedCardSprite.SetActive(false);
//            GameManager.instance.jokerSelectedCardSprite.SetActive(false);
//            GameManager.instance.seventhSelectedCardSprite.SetActive(false);
//        }
//        else if (trumpRange == 2)
//        {
//            westPlayerTrump = TrumpGroup.Diamond;
//            GameManager.instance.trumpText29.text = "Diamond";

//            GameManager.instance.clubSelectedCardSprite.SetActive(false);
//            GameManager.instance.spadeSelectedCardSprite.SetActive(false);
//            GameManager.instance.diamondSelectedCardSprite.SetActive(true);
//            GameManager.instance.heartSelectedCardSprite.SetActive(false);
//            GameManager.instance.jokerSelectedCardSprite.SetActive(false);
//            GameManager.instance.seventhSelectedCardSprite.SetActive(false);
//        }
//        else if (trumpRange == 3)
//        {
//            westPlayerTrump = TrumpGroup.Heart;
//            GameManager.instance.trumpText29.text = "Heart";

//            GameManager.instance.clubSelectedCardSprite.SetActive(false);
//            GameManager.instance.spadeSelectedCardSprite.SetActive(false);
//            GameManager.instance.diamondSelectedCardSprite.SetActive(false);
//            GameManager.instance.heartSelectedCardSprite.SetActive(true);
//            GameManager.instance.jokerSelectedCardSprite.SetActive(false);
//            GameManager.instance.seventhSelectedCardSprite.SetActive(false);
//        }
//        //else if (trumpRange == 4)
//        //{
//        //    westPlayerTrump = TrumpGroup.Joker;
//        //    GameManager.instance.trumpText29.text = "Joker";

//        //    GameManager.instance.clubSelectedCardSprite.SetActive(false);
//        //    GameManager.instance.spadeSelectedCardSprite.SetActive(false);
//        //    GameManager.instance.diamondSelectedCardSprite.SetActive(false);
//        //    GameManager.instance.heartSelectedCardSprite.SetActive(false);
//        //    GameManager.instance.jokerSelectedCardSprite.SetActive(true);
//        //    GameManager.instance.seventhSelectedCardSprite.SetActive(false);
//        //}
//        //else if (trumpRange == 5)
//        //{
//        //    westPlayerTrump = TrumpGroup.Seventh;
//        //    GameManager.instance.trumpText29.text = "7";

//        //    GameManager.instance.clubSelectedCardSprite.SetActive(false);
//        //    GameManager.instance.spadeSelectedCardSprite.SetActive(false);
//        //    GameManager.instance.diamondSelectedCardSprite.SetActive(false);
//        //    GameManager.instance.heartSelectedCardSprite.SetActive(false);
//        //    GameManager.instance.jokerSelectedCardSprite.SetActive(false);
//        //    GameManager.instance.seventhSelectedCardSprite.SetActive(true);
//        //}
//    }



//    public void DecideTrumpOrPass()
//    {
//        Dictionary<CardGroup, int> suitCount = new Dictionary<CardGroup, int>();
//        foreach (var card in cardsOnHand)
//        {
//            var cardGroup = card.GetComponent<CardSwipeController>().cardGroup;
//            if (!suitCount.ContainsKey(cardGroup))
//                suitCount[cardGroup] = 0;
//            suitCount[cardGroup]++;
//        }

//        if (suitCount.Count == 0 || suitCount.Values.Max() < 2)
//        {
//            GameManager.instance.PassFirstTrump();
//            return;
//        }

//        CardGroup chosenTrump = suitCount.OrderByDescending(x => x.Value).First().Key;
//        GameManager.instance.secondTrumpSelectedText.text = chosenTrump.ToString();


//        int aiIndex = this.playerIndex;
//        GameManager.instance.TrumpIconSetupForPlayer(aiIndex, chosenTrump);

//        GameManager.instance.secondTrumpPanel.SetActive(false);

//        GameManager.instance.isFinalTrumpSelescted = true;
//        GameManager.instance.OnFinalTrumpSelectedFunc();
//    }



//    public void PlayTurn()
//    {
//        CardServingFunc(playerIndex);
//    }

//    public void CardServingFunc(int playerIndex)
//    {
//        if (isPlayer3ServedCard) return;
//        CardSwipeController card = ChooseLegalCard();
//        cardsOnHand.Remove(card.gameObject);
//        GameManager.instance.selectedAndServedThirdPlayer = card.gameObject;
//        AnimateServe(card);
//    }

//    private void AnimateServe(CardSwipeController card)
//    {
//        Transform target = GameManager.instance.boardMidPoints[playerIndex];
//        Vector3 finalRotation = target.rotation.eulerAngles;

//        card.transform.DOScale(Vector3.one * 0.5f, 0.15f).SetEase(Ease.OutSine);
//        card.transform.DOMove(
//            GameManager.instance.boardMidPoints[playerIndex].position,
//            0.5f
//        );
//        card.transform.DORotate(new Vector3(0, 0, 45), 0.25f).SetEase(Ease.OutQuad).OnComplete(() =>
//        {
//            card.transform.DOScale(Vector3.one * 0.75f, 0.15f).SetEase(Ease.OutSine);
//            card.transform.DORotate(finalRotation, 0.25f).SetEase(Ease.InQuad).OnComplete(() =>
//            {
//                CardEvaluator.AssignCardGroupAndRank(card);
//                CardEvaluator.EvaluateCardValue(card, "Player3", GameManager.instance.trumpCardGroup);
//                TrickManager.instance.AddCardToTrick(card, playerIndex);
//                isPlayer3ServedCard = true;

//                TrickManager.instance.isPlayerServedCard = true;
//            });

//        });

//        //card.transform.DOMove(
//        //    GameManager.instance.boardMidPoints[playerIndex].position,
//        //    0.5f
//        //).OnComplete(() =>
//        //{
//        //    CardEvaluator.AssignCardGroupAndRank(card);
//        //    CardEvaluator.EvaluateCardValue(card, "Player3", GameManager.instance.trumpCardGroup);
//        //    TrickManager.instance.AddCardToTrick(card, playerIndex);
//        //    isPlayer3ServedCard = true;
//        //    //PlayerTurnSystem.instance.OnPlayerFinishedTurn();
//        //});
//    }

//    private CardSwipeController ChooseLegalCard()
//    {
//        CardGroup lead = TrickManager.instance.leadCardGroup;

//        bool hasLead =
//            GameManager.instance.DoesPlayerHaveLeadSuit(playerIndex, lead);

//        if (hasLead)
//        {
//            var sameSuit = cardsOnHand
//                .Select(c => c.GetComponent<CardSwipeController>())
//                .Where(c => c.cardGroup == lead)
//                .ToList();

//            if (sameSuit.Count > 0)
//                return sameSuit[Random.Range(0, sameSuit.Count)];
//        }

//        return cardsOnHand[Random.Range(0, cardsOnHand.Count)]
//            .GetComponent<CardSwipeController>();
//    }



//    public void CardServingFunc2(int playerNumber)
//    {
//        if (cardsOnHand.Count == 0) return;

//        Quaternion Trotation = GameManager.instance.boardMidPoints[playerNumber].rotation;
//        Transform targetTransform = GameManager.instance.boardMidPoints[playerNumber];
//        Vector3 finalRotation = targetTransform.rotation.eulerAngles;

//        CardSwipeController cardToPlay = ChooseLegalCard();
//        cardsOnHand.Remove(cardToPlay.gameObject);

//        Transform target = GameManager.instance.boardMidPoints[playerNumber];

//        GameManager.instance.selectedAndServedThirdPlayer = cardToPlay.gameObject;

//        cardToPlay.transform.DOMove(GameManager.instance.boardMidPoints[playerNumber].position, durationTime).SetEase(Ease.OutQuad);
//        cardToPlay.transform.DORotate(new Vector3(0, 0, 0), 0.25f).SetEase(Ease.OutQuad)
//            .OnComplete(() =>
//            {
//                TrickManager.instance.AddCardToTrick(
//                    cardToPlay.GetComponent<CardSwipeController>(),
//                    playerIndex
//                );

//                CardEvaluator.AssignCardGroupAndRank(
//                    cardToPlay.GetComponent<CardSwipeController>()
//                );

//                CardEvaluator.EvaluateCardValue(
//                    cardToPlay.GetComponent<CardSwipeController>(),
//                    "Player2",
//                    GameManager.instance.trumpCardGroup
//                );

//                TrickManager.instance.isPlayer3ServedCard = false;
//                PlayerTurnSystem.instance.is3rdPlayerTurn = false;
//                PlayerTurnSystem.instance.is4thPlayerTurn = true;
//                PlayerTurnSystem.instance.isFourthAiplayerAreDealer = true;
//                //StartCoroutine(WaitNextTurn());
//            });
//    }



//    private IEnumerator WaitNextTurn()
//    {
//        PlayerTurnSystem.instance.turnCount++;

//        PlayerTurnSystem.instance.turnIndicatorP3.SetActive(false);

//        yield return new WaitForSeconds(1f);

//        if (PlayerTurnSystem.instance.turnCount == 4)
//        {
//            PlayerTurnSystem.instance.turnCount = 0;

//            PlayerTurnSystem.instance.SetTurn(TrickManager.instance.currentPlayerIndex);
//        }
//        else
//        {

//        }
//    }


//    private GameObject ChooseLegalCard2()
//    {

//        CardGroup leadGroup = TrickManager.instance.leadCardGroup;
//        bool hasLead = GameManager.instance.DoesPlayerHaveLeadSuit(2, leadGroup);


//        if (hasLead)
//        {
//            var sameSuit = cardsOnHand
//                .Where(c => c.GetComponent<CardSwipeController>().cardGroup == leadGroup)
//                .ToList();

//            if (sameSuit.Count > 0)
//                return sameSuit[Random.Range(0, sameSuit.Count)];
//        }


//        return cardsOnHand[Random.Range(0, cardsOnHand.Count)];
//    }



//    public void CardServingFuncOld(int playerNumber)
//    {
//        if (cardsOnHand == null || cardsOnHand.Count == 0) return;

//        Quaternion Trotation = GameManager.instance.boardMidPoints[playerNumber].rotation;
//        Transform targetTransform = GameManager.instance.boardMidPoints[playerNumber];
//        Vector3 finalRotation = targetTransform.rotation.eulerAngles;


//        bool hasLead = TrickManager.instance.currentTrick != null && TrickManager.instance.currentTrick.Count > 0;
//        CardGroup leadGroup = hasLead ? TrickManager.instance.currentTrick[0].cardGroup : CardGroup.Spade; // default ignored when hasLead==false

//        string trumpString = GameManager.instance.secondTrumpSelectedText != null ? GameManager.instance.secondTrumpSelectedText.text : "";

//        GameObject cardToPlay = null;

//        if (hasLead)
//        {
//            var leadGroupCards = cardsOnHand.FindAll(c => c.GetComponent<CardSwipeController>().cardGroup == leadGroup);
//            if (leadGroupCards.Count > 0)
//            {
//                cardToPlay = leadGroupCards[Random.Range(0, leadGroupCards.Count)];
//            }
//        }

//        if (cardToPlay == null && !string.IsNullOrEmpty(trumpString))
//        {
//            var trumpCards = cardsOnHand.FindAll(c => c.GetComponent<CardSwipeController>().cardNameByGroup == trumpString
//                                                       || c.GetComponent<CardSwipeController>().isItTrumpCardGroup);
//            if (trumpCards.Count > 0)
//            {
//                cardToPlay = trumpCards[Random.Range(0, trumpCards.Count)];
//            }
//        }

//        if (cardToPlay == null)
//        {
//            cardToPlay = cardsOnHand[Random.Range(0, cardsOnHand.Count)];
//        }

//        cardsOnHand.Remove(cardToPlay);

//        randomThirdPlayerCard = 0;



//        GameManager.instance.selectedAndServedThirdPlayer = cardToPlay;

//        cardToPlay.transform.DOMove(GameManager.instance.boardMidPoints[playerNumber].position, durationTime).SetEase(Ease.OutQuad);
//        cardToPlay.transform.DORotate(new Vector3(0, 0, 45), 0.25f).SetEase(Ease.OutQuad).OnComplete(() =>
//        {
//            cardToPlay.transform.DORotate(finalRotation, 0.25f).SetEase(Ease.InQuad).OnComplete(() =>
//                {
//                    //TrickManager.instance.AddCardToTrick(cardToPlay.GetComponent<CardSwipeController>());
//                    StartCoroutine(WaitNextTurn());
//                });

//            GameObject selectedClickedCardGobj = cardToPlay;

//            selectedClickedCardGobj.GetComponent<CardSwipeController>().cardName = selectedClickedCardGobj.GetComponent<SpriteRenderer>().sprite.name;

//            CardEvaluator.AssignCardGroupAndRank(selectedClickedCardGobj.GetComponent<CardSwipeController>());

//            //////CardEvaluator.EvaluateCardValue(selectedClickedCardGobj.GetComponent<CardSwipeController>(), "Player3", GameManager.instance.trumpGroup);

//        });
//    }



//    public void GetLeadCard()
//    {
//        PlayerTurnSystem.instance.leadCardText.text = cardsOnHand[randomThirdPlayerCard].gameObject.GetComponent<CardSwipeController>().cardNameByGroup;
//        GameManager.instance.player4CardNumber = cardsOnHand[randomThirdPlayerCard].gameObject.GetComponent<CardSwipeController>().playerCardNumber;
//    }
//}


using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class AiPlayerThreeController : MonoBehaviour
{
    public static event Action OnPlayerThreeServeCard;
    public List<GameObject> cardsOnHand;
    public float durationTime;
    public int randomThirdPlayerCard, playerIndex;

    public Text bidText;
    public bool isDealer, isPlayer3ServedCard;
    public bool isBidPass;

    public TrumpGroup westPlayerTrump;


    private void OnEnable()
    {
        PlayerTurnSystem.OnWhoosePlayerTurn += PlayerAsDealerTurn;
    }

    private void OnDisable()
    {
        PlayerTurnSystem.OnWhoosePlayerTurn -= PlayerAsDealerTurn;
    }

    private void PlayerAsDealerTurn(WhoosePlayerTurn playerTurn)
    {
        if (playerTurn == WhoosePlayerTurn.Player3 && PlayerTurnSystem.instance.isthirdAiplayerAreDealer && !TrickManager.instance.isTrickWinned)
        {
            CardServingFunc(2);
        }
    }

    private void Update()
    {
        if (PlayerTurnSystem.instance.is3rdPlayerTurn && !PlayerTurnSystem.instance.isthirdAiplayerAreDealer && !TrickManager.instance.isPlayer3ServedCard
            && !TrickManager.instance.isTrickWinned)
        {
            //CardServingFunc(2);
            TrickManager.instance.isPlayer3ServedCard = true;
        }
    }

    //============== Added Newly for Bidding System ==============
    //public int GetTotalPoints(List<GameObject> cardsOnHand)
    //{
    //    int totalPoints = 0;
    //    foreach (var card in cardsOnHand)
    //    {
    //        totalPoints += ConvertCardValue(card.GetComponent<CardSwipeController>().cardNumber);
    //    }
    //    return totalPoints;
    //}

    //public int GetTotalPoints(List<GameObject> cardsOnHand)
    //{
    //    int totalPoints = 0;
    //    foreach (var card in cardsOnHand)
    //    {
    //        totalPoints += GameManager.instance.ConvertCardValue(card.GetComponent<CardSwipeController>().playerCardNumber);
    //    }
    //    return totalPoints;
    //}

    //public void BidDecidingFunc(int playerIndex)
    //{
    //    int highestBid = BiddingManager.instance.highestBid;
    //    int minBid = Mathf.Max(highestBid + 1, 16); // Min bid is at least one higher than the current highest bid
    //    int maxBid = Mathf.Min(minBid + 2, 28); // Max bid is limited by the rules

    //    // Get the AI player's total points
    //    int aiPoints = GetTotalPoints(cardsOnHand);

    //    int bid = 0;

    //    // If Player 3 has enough points to continue, they should either bid higher or pass
    //    if (playerIndex == 2 && highestBid > 0)
    //    {
    //        if (aiPoints >= highestBid)
    //        {
    //            bid = Mathf.Max(highestBid + 1, aiPoints); // If they have enough points, raise the bid
    //            BiddingManager.instance.PlaceBid(playerIndex, bid);
    //            bidText.text = bid.ToString();
    //            isBidPass = false;
    //        }
    //        else
    //        {
    //            BiddingManager.instance.PlaceBid(playerIndex, 0); // Pass
    //            bidText.text = "Pass";
    //            isBidPass = true;
    //        }
    //        return;
    //    }

    //    // If AI's total points are lower than the minimum bid, it passes
    //    if (aiPoints < minBid)
    //    {
    //        BiddingManager.instance.PlaceBid(playerIndex, 0); // Pass
    //        bidText.text = "Pass";
    //        isBidPass = true;
    //        return;
    //    }

    //    // AI places a bid based on their points and the current highest bid
    //    bid = Random.Range(minBid, Mathf.Min(maxBid, aiPoints) + 1);

    //    if (aiPoints >= highestBid)
    //    {
    //        bid = Mathf.Max(bid, highestBid + 1); // Outbid the current bid if AI has more points
    //        BiddingManager.instance.PlaceBid(playerIndex, bid);
    //        bidText.text = bid.ToString();
    //        isBidPass = false;
    //    }
    //    else
    //    {
    //        BiddingManager.instance.PlaceBid(playerIndex, 0); // Pass
    //        bidText.text = "Pass";
    //        isBidPass = true;
    //    }

    //    Debug.Log("AI " + playerIndex + " deciding bid with points: " + aiPoints);
    //}



    //==================================================================================================================

    //public void BidDecidingFunc(int playerIndex)
    //{
    //    int highestBid = BiddingManager.instance.highestBid;
    //    int minBid = Mathf.Max(highestBid + 1, 16); // Min bid is at least one higher than the current highest bid
    //    int maxBid = Mathf.Min(minBid + 2, 28); // Max bid is limited by the rules

    //    // Get the AI player's total points
    //    int aiPoints = GetTotalPoints(cardsOnHand);

    //    // If the AI's total points are lower than the minimum bid, it passes
    //    if (aiPoints < minBid)
    //    {
    //        BiddingManager.instance.PlaceBid(playerIndex, 0); // Pass
    //        bidText.text = "Pass";
    //        isBidPass = true;
    //        return;
    //    }

    //    // AI has enough points to place a bid
    //    // The AI can bid higher than the current highest bid, but not more than maxBid
    //    int bid = Random.Range(minBid, Mathf.Min(maxBid, aiPoints) + 1);

    //    // If AI has enough points to outbid the highest bid, it will bid higher
    //    if (aiPoints >= highestBid)
    //    {
    //        bid = Mathf.Max(bid, highestBid + 1);
    //        BiddingManager.instance.PlaceBid(playerIndex, bid);
    //        bidText.text = bid.ToString();
    //        isBidPass = false;
    //    }
    //    else
    //    {
    //        // AI passes if it can't meet the bid
    //        BiddingManager.instance.PlaceBid(playerIndex, 0); // Pass
    //        bidText.text = "Pass";
    //        isBidPass = true;
    //    }

    //    Debug.Log("AI " + playerIndex + " deciding bid with points: " + aiPoints);
    //}

    //==================================================================================================================

    public void BidDecidingFunc(int index)
    {
        int highestBid = BiddingManager.instance.highestBid;

        int minBid = Mathf.Max(highestBid + 1, 16);
        int maxBid = Mathf.Min(minBid + 2, 28);

        int roll = Random.Range(0, 100);


        if (highestBid >= 26 && roll < 70)
        {
            // [DISABLED] BiddingManager.instance.PlaceBid(index, 0);
            bidText.text = "Pass";
            isBidPass = true;
            return;
        }


        if (minBid > 18)
        {
            // [DISABLED] BiddingManager.instance.PlaceBid(index, 0);
            bidText.text = "Pass";
            isBidPass = true;
            return;
        }

        int bid = Random.Range(minBid, maxBid + 1);

        // [DISABLED] BiddingManager.instance.PlaceBid(index, bid);
        bidText.text = bid.ToString();
        isBidPass = false;

        Debug.Log("AI " + index + " deciding bid");
    }



    public void DecideTrumpFor29() /// player er kache koyta power card ache , jack , nine , A eisob card gula boro rank er card 
    {
        int trumpRange = Random.Range(0, 5);

        if (trumpRange == 0)
        {
            westPlayerTrump = TrumpGroup.Spade;
            GameManager.instance.trumpText29.text = "Spade";

            GameManager.instance.clubSelectedCardSprite.SetActive(false);
            GameManager.instance.spadeSelectedCardSprite.SetActive(true);
            GameManager.instance.diamondSelectedCardSprite.SetActive(false);
            GameManager.instance.heartSelectedCardSprite.SetActive(false);
            GameManager.instance.jokerSelectedCardSprite.SetActive(false);
            GameManager.instance.seventhSelectedCardSprite.SetActive(false);
        }
        else if (trumpRange == 1)
        {
            westPlayerTrump = TrumpGroup.Club;
            GameManager.instance.trumpText29.text = "Club";

            GameManager.instance.clubSelectedCardSprite.SetActive(true);
            GameManager.instance.spadeSelectedCardSprite.SetActive(false);
            GameManager.instance.diamondSelectedCardSprite.SetActive(false);
            GameManager.instance.heartSelectedCardSprite.SetActive(false);
            GameManager.instance.jokerSelectedCardSprite.SetActive(false);
            GameManager.instance.seventhSelectedCardSprite.SetActive(false);
        }
        else if (trumpRange == 2)
        {
            westPlayerTrump = TrumpGroup.Diamond;
            GameManager.instance.trumpText29.text = "Diamond";

            GameManager.instance.clubSelectedCardSprite.SetActive(false);
            GameManager.instance.spadeSelectedCardSprite.SetActive(false);
            GameManager.instance.diamondSelectedCardSprite.SetActive(true);
            GameManager.instance.heartSelectedCardSprite.SetActive(false);
            GameManager.instance.jokerSelectedCardSprite.SetActive(false);
            GameManager.instance.seventhSelectedCardSprite.SetActive(false);
        }
        else if (trumpRange == 3)
        {
            westPlayerTrump = TrumpGroup.Heart;
            GameManager.instance.trumpText29.text = "Heart";

            GameManager.instance.clubSelectedCardSprite.SetActive(false);
            GameManager.instance.spadeSelectedCardSprite.SetActive(false);
            GameManager.instance.diamondSelectedCardSprite.SetActive(false);
            GameManager.instance.heartSelectedCardSprite.SetActive(true);
            GameManager.instance.jokerSelectedCardSprite.SetActive(false);
            GameManager.instance.seventhSelectedCardSprite.SetActive(false);
        }
        //else if (trumpRange == 4)
        //{
        //    westPlayerTrump = TrumpGroup.Joker;
        //    GameManager.instance.trumpText29.text = "Joker";

        //    GameManager.instance.clubSelectedCardSprite.SetActive(false);
        //    GameManager.instance.spadeSelectedCardSprite.SetActive(false);
        //    GameManager.instance.diamondSelectedCardSprite.SetActive(false);
        //    GameManager.instance.heartSelectedCardSprite.SetActive(false);
        //    GameManager.instance.jokerSelectedCardSprite.SetActive(true);
        //    GameManager.instance.seventhSelectedCardSprite.SetActive(false);
        //}
        //else if (trumpRange == 5)
        //{
        //    westPlayerTrump = TrumpGroup.Seventh;
        //    GameManager.instance.trumpText29.text = "7";

        //    GameManager.instance.clubSelectedCardSprite.SetActive(false);
        //    GameManager.instance.spadeSelectedCardSprite.SetActive(false);
        //    GameManager.instance.diamondSelectedCardSprite.SetActive(false);
        //    GameManager.instance.heartSelectedCardSprite.SetActive(false);
        //    GameManager.instance.jokerSelectedCardSprite.SetActive(false);
        //    GameManager.instance.seventhSelectedCardSprite.SetActive(true);
        //}
    }



    public void DecideTrumpOrPass()
    {
        Dictionary<CardGroup, int> suitCount = new Dictionary<CardGroup, int>();
        foreach (var card in cardsOnHand)
        {
            var cardGroup = card.GetComponent<CardSwipeController>().cardGroup;
            if (!suitCount.ContainsKey(cardGroup))
                suitCount[cardGroup] = 0;
            suitCount[cardGroup]++;
        }

        if (suitCount.Count == 0 || suitCount.Values.Max() < 2)
        {
            GameManager.instance.PassFirstTrump();
            return;
        }

        CardGroup chosenTrump = suitCount.OrderByDescending(x => x.Value).First().Key;
        GameManager.instance.secondTrumpSelectedText.text = chosenTrump.ToString();


        int aiIndex = this.playerIndex;
        GameManager.instance.TrumpIconSetupForPlayer(aiIndex, chosenTrump);

        GameManager.instance.secondTrumpPanel.SetActive(false);

        GameManager.instance.isFinalTrumpSelescted = true;
        GameManager.instance.OnFinalTrumpSelectedFunc();
    }



    public void PlayTurn()
    {
        CardServingFunc(playerIndex);
    }

    public void CardServingFunc(int playerIndex)
    {
        if (isPlayer3ServedCard) return;
        CardSwipeController card = ChooseLegalCard();
        cardsOnHand.Remove(card.gameObject);
        GameManager.instance.selectedAndServedThirdPlayer = card.gameObject;
        AnimateServe(card);
    }

    private void AnimateServe(CardSwipeController card)
    {
        Transform target = GameManager.instance.boardMidPoints[playerIndex];
        Vector3 finalRotation = target.rotation.eulerAngles;

        card.transform.DOScale(Vector3.one * 0.5f, 0.15f).SetEase(Ease.OutSine);
        card.transform.DOMove(
            GameManager.instance.boardMidPoints[playerIndex].position,
            0.5f
        );
        card.transform.DORotate(new Vector3(0, 0, 45), 0.25f).SetEase(Ease.OutQuad).OnComplete(() =>
        {
            card.transform.DOScale(Vector3.one * 0.75f, 0.15f).SetEase(Ease.OutSine);
            card.transform.DORotate(finalRotation, 0.25f).SetEase(Ease.InQuad).OnComplete(() =>
            {
                CardEvaluator.AssignCardGroupAndRank(card);
                CardEvaluator.EvaluateCardValue(card, "Player3", GameManager.instance.trumpCardGroup);
                TrickManager.instance.AddCardToTrick(card, playerIndex);
                isPlayer3ServedCard = true;

                TrickManager.instance.isPlayerServedCard = true;
            });

        });

        //card.transform.DOMove(
        //    GameManager.instance.boardMidPoints[playerIndex].position,
        //    0.5f
        //).OnComplete(() =>
        //{
        //    CardEvaluator.AssignCardGroupAndRank(card);
        //    CardEvaluator.EvaluateCardValue(card, "Player3", GameManager.instance.trumpCardGroup);
        //    TrickManager.instance.AddCardToTrick(card, playerIndex);
        //    isPlayer3ServedCard = true;
        //    //PlayerTurnSystem.instance.OnPlayerFinishedTurn();
        //});
    }

    private CardSwipeController ChooseLegalCard()
    {
        CardGroup lead = TrickManager.instance.leadCardGroup;

        bool hasLead =
            GameManager.instance.DoesPlayerHaveLeadSuit(playerIndex, lead);

        if (hasLead)
        {
            var sameSuit = cardsOnHand
                .Select(c => c.GetComponent<CardSwipeController>())
                .Where(c => c.cardGroup == lead)
                .ToList();

            if (sameSuit.Count > 0)
                return sameSuit[Random.Range(0, sameSuit.Count)];
        }

        return cardsOnHand[Random.Range(0, cardsOnHand.Count)]
            .GetComponent<CardSwipeController>();
    }



    public void CardServingFunc2(int playerNumber)
    {
        if (cardsOnHand.Count == 0) return;

        Quaternion Trotation = GameManager.instance.boardMidPoints[playerNumber].rotation;
        Transform targetTransform = GameManager.instance.boardMidPoints[playerNumber];
        Vector3 finalRotation = targetTransform.rotation.eulerAngles;

        CardSwipeController cardToPlay = ChooseLegalCard();
        cardsOnHand.Remove(cardToPlay.gameObject);

        Transform target = GameManager.instance.boardMidPoints[playerNumber];

        GameManager.instance.selectedAndServedThirdPlayer = cardToPlay.gameObject;

        cardToPlay.transform.DOMove(GameManager.instance.boardMidPoints[playerNumber].position, durationTime).SetEase(Ease.OutQuad);
        cardToPlay.transform.DORotate(new Vector3(0, 0, 0), 0.25f).SetEase(Ease.OutQuad)
            .OnComplete(() =>
            {
                TrickManager.instance.AddCardToTrick(
                    cardToPlay.GetComponent<CardSwipeController>(),
                    playerIndex
                );

                CardEvaluator.AssignCardGroupAndRank(
                    cardToPlay.GetComponent<CardSwipeController>()
                );

                CardEvaluator.EvaluateCardValue(
                    cardToPlay.GetComponent<CardSwipeController>(),
                    "Player2",
                    GameManager.instance.trumpCardGroup
                );

                TrickManager.instance.isPlayer3ServedCard = false;
                PlayerTurnSystem.instance.is3rdPlayerTurn = false;
                PlayerTurnSystem.instance.is4thPlayerTurn = true;
                PlayerTurnSystem.instance.isFourthAiplayerAreDealer = true;
                //StartCoroutine(WaitNextTurn());
            });
    }



    private IEnumerator WaitNextTurn()
    {
        PlayerTurnSystem.instance.turnCount++;

        PlayerTurnSystem.instance.turnIndicatorP3.SetActive(false);

        yield return new WaitForSeconds(1f);

        if (PlayerTurnSystem.instance.turnCount == 4)
        {
            PlayerTurnSystem.instance.turnCount = 0;

            PlayerTurnSystem.instance.SetTurn(TrickManager.instance.currentPlayerIndex);
        }
        else
        {

        }
    }


    private GameObject ChooseLegalCard2()
    {

        CardGroup leadGroup = TrickManager.instance.leadCardGroup;
        bool hasLead = GameManager.instance.DoesPlayerHaveLeadSuit(2, leadGroup);


        if (hasLead)
        {
            var sameSuit = cardsOnHand
                .Where(c => c.GetComponent<CardSwipeController>().cardGroup == leadGroup)
                .ToList();

            if (sameSuit.Count > 0)
                return sameSuit[Random.Range(0, sameSuit.Count)];
        }


        return cardsOnHand[Random.Range(0, cardsOnHand.Count)];
    }



    public void CardServingFuncOld(int playerNumber)
    {
        if (cardsOnHand == null || cardsOnHand.Count == 0) return;

        Quaternion Trotation = GameManager.instance.boardMidPoints[playerNumber].rotation;
        Transform targetTransform = GameManager.instance.boardMidPoints[playerNumber];
        Vector3 finalRotation = targetTransform.rotation.eulerAngles;


        bool hasLead = TrickManager.instance.currentTrick != null && TrickManager.instance.currentTrick.Count > 0;
        CardGroup leadGroup = hasLead ? TrickManager.instance.currentTrick[0].cardGroup : CardGroup.Spade; // default ignored when hasLead==false

        string trumpString = GameManager.instance.secondTrumpSelectedText != null ? GameManager.instance.secondTrumpSelectedText.text : "";

        GameObject cardToPlay = null;

        if (hasLead)
        {
            var leadGroupCards = cardsOnHand.FindAll(c => c.GetComponent<CardSwipeController>().cardGroup == leadGroup);
            if (leadGroupCards.Count > 0)
            {
                cardToPlay = leadGroupCards[Random.Range(0, leadGroupCards.Count)];
            }
        }

        if (cardToPlay == null && !string.IsNullOrEmpty(trumpString))
        {
            var trumpCards = cardsOnHand.FindAll(c => c.GetComponent<CardSwipeController>().cardNameByGroup == trumpString
                                                       || c.GetComponent<CardSwipeController>().isItTrumpCardGroup);
            if (trumpCards.Count > 0)
            {
                cardToPlay = trumpCards[Random.Range(0, trumpCards.Count)];
            }
        }

        if (cardToPlay == null)
        {
            cardToPlay = cardsOnHand[Random.Range(0, cardsOnHand.Count)];
        }

        cardsOnHand.Remove(cardToPlay);

        randomThirdPlayerCard = 0;



        GameManager.instance.selectedAndServedThirdPlayer = cardToPlay;

        cardToPlay.transform.DOMove(GameManager.instance.boardMidPoints[playerNumber].position, durationTime).SetEase(Ease.OutQuad);
        cardToPlay.transform.DORotate(new Vector3(0, 0, 45), 0.25f).SetEase(Ease.OutQuad).OnComplete(() =>
        {
            cardToPlay.transform.DORotate(finalRotation, 0.25f).SetEase(Ease.InQuad).OnComplete(() =>
            {
                //TrickManager.instance.AddCardToTrick(cardToPlay.GetComponent<CardSwipeController>());
                StartCoroutine(WaitNextTurn());
            });

            GameObject selectedClickedCardGobj = cardToPlay;

            selectedClickedCardGobj.GetComponent<CardSwipeController>().cardName = selectedClickedCardGobj.GetComponent<SpriteRenderer>().sprite.name;

            CardEvaluator.AssignCardGroupAndRank(selectedClickedCardGobj.GetComponent<CardSwipeController>());

            //////CardEvaluator.EvaluateCardValue(selectedClickedCardGobj.GetComponent<CardSwipeController>(), "Player3", GameManager.instance.trumpGroup);

        });
    }



    public void GetLeadCard()
    {
        PlayerTurnSystem.instance.leadCardText.text = cardsOnHand[randomThirdPlayerCard].gameObject.GetComponent<CardSwipeController>().cardNameByGroup;
        GameManager.instance.player4CardNumber = cardsOnHand[randomThirdPlayerCard].gameObject.GetComponent<CardSwipeController>().playerCardNumber;
    }
}
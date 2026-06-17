//using DG.Tweening;
//using System;
//using System.Collections;
//using System.Collections.Generic;
//using System.Linq;
//using UnityEngine;
//using UnityEngine.UI;
//using Random = UnityEngine.Random;

//public class AiPlayerTwoController : MonoBehaviour
//{
//    public static event Action OnPlayerTwoServeCard;
//    public List<GameObject> cardsOnHand;
//    public float durationTime;
//    public GameObject selectedCard;
//    public int randomThirdPlayerCard, playerIndex;
//    public bool isDealAtFirstTime;
//    public CardGroup chosenTrump;
//    public int chooseBidValue;
//    public Text bidText;
//    public bool isDealer, isPlaye2ServedCard;
//    public bool isBidPass;

//    public TrumpGroup southPlayerTrump;


//    private void OnEnable()
//    {
//        if (isDealAtFirstTime)
//        {
//            PlayerTurnSystem.OnWhoosePlayerTurn += PlayerAsDealerTurn;
//        }

//    }

//    private void OnDisable()
//    {
//        PlayerTurnSystem.OnWhoosePlayerTurn -= PlayerAsDealerTurn;
//    }

//    private void PlayerAsDealerTurn(WhoosePlayerTurn playerTurn)
//    {
//        if (playerTurn == WhoosePlayerTurn.Player3 && PlayerTurnSystem.instance.isSecondAiplayerAreDealer)
//        {
//            CardServingFunc(1);
//        }
//    }

//    private void Update()
//    {
//        if (PlayerTurnSystem.instance.is2ndPlayerTurn && PlayerTurnSystem.instance.isSecondAiplayerAreDealer && !TrickManager.instance.isPlayer2ServedCard
//            && !TrickManager.instance.isTrickWinned)
//        {
//            //CardServingFunc(1);
//            TrickManager.instance.isPlayer2ServedCard = true;
//            PlayerTurnSystem.instance.isSecondAiplayerAreDealer = false;
//        }
//    }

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

//    //    // If the first player passes, second player should definitely bid if they have points
//    //    if (playerIndex == 1 && highestBid == 0) // First player passed (bid is 0)
//    //    {
//    //        // Player 2 should bid 16 if they have points
//    //        if (aiPoints > 0)
//    //        {
//    //            BiddingManager.instance.PlaceBid(playerIndex, 16); // Set the minimum possible bid (16)
//    //            bidText.text = "16"; // Update UI with the bid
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

//    //    // AI can place a bid higher than the current highest bid but within the allowed range
//    //    int bid = Random.Range(minBid, Mathf.Min(maxBid, aiPoints) + 1);

//    //    // If AI has enough points to outbid the highest bid, it will bid higher
//    //    if (aiPoints >= highestBid)
//    //    {
//    //        bid = Mathf.Max(bid, highestBid + 1); // Raise the bid above the highest bid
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
//            BiddingManager.instance.PlaceBid(index, 0); // pass
//            bidText.text = "Pass";
//            isBidPass = true;
//            return;
//        }


//        if (minBid > 17)
//        {
//            BiddingManager.instance.PlaceBid(index, 0);
//            bidText.text = "Pass";
//            isBidPass = true;
//            return;
//        }

//        //if (BiddingManager.instance.isPlayerBid && BiddingManager.instance.activeBidders[1] == 1)
//        if (BiddingManager.instance.isPlayerBid)
//        {
//            int bid = Random.Range(minBid, maxBid + 1);

//            BiddingManager.instance.PlaceBid(index, bid);
//            bidText.text = bid.ToString();
//            isBidPass = false;

//            Debug.Log("AI " + index + " deciding bid");
//            BiddingManager.instance.isPlayerBid = false;
//        }
//        else
//        {
//            int bid = Random.Range(minBid, maxBid + 1);

//            BiddingManager.instance.PlaceBid(index, bid);
//            bidText.text = bid.ToString();
//            isBidPass = false;

//            Debug.Log("AI " + index + " deciding bid");
//            BiddingManager.instance.isPlayerBid = false;
//        }

//    }




//    public void DecideTrumpFor29() /// player er kache koyta power card ache , jack , nine , A eisob card gula boro rank er card 
//    {
//        //int trumpRange = Random.Range(0, 5);
//        int trumpRange = Random.Range(0, 4);

//        if (trumpRange == 0)
//        {
//            southPlayerTrump = TrumpGroup.Spade;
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
//            southPlayerTrump = TrumpGroup.Club;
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
//            southPlayerTrump = TrumpGroup.Diamond;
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
//            southPlayerTrump = TrumpGroup.Heart;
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
//        //    southPlayerTrump = TrumpGroup.Joker;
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
//        //    southPlayerTrump = TrumpGroup.Seventh;
//        //    GameManager.instance.trumpText29.text = "7";

//        //    GameManager.instance.clubSelectedCardSprite.SetActive(false);
//        //    GameManager.instance.spadeSelectedCardSprite.SetActive(false);
//        //    GameManager.instance.diamondSelectedCardSprite.SetActive(false);
//        //    GameManager.instance.heartSelectedCardSprite.SetActive(false);
//        //    GameManager.instance.jokerSelectedCardSprite.SetActive(false);
//        //    GameManager.instance.seventhSelectedCardSprite.SetActive(true);
//        //}

//    }



//    public void PlayTurn()
//    {
//        CardServingFunc(playerIndex);
//    }

//    public void CardServingFunc(int playerIndex)
//    {
//        if (isPlaye2ServedCard) return;
//        CardSwipeController card = ChooseLegalCard();
//        cardsOnHand.Remove(card.gameObject);
//        GameManager.instance.selectedAndServedSecondPlayer = card.gameObject;
//        AnimateServe(card);
//    }

//    private void AnimateServe(CardSwipeController card)
//    {
//        Transform target = GameManager.instance.boardMidPoints[playerIndex];
//        Vector3 finalRotation = target.rotation.eulerAngles;

//        card.transform.DOScale(Vector3.one*0.5f, 0.15f).SetEase(Ease.OutSine);
//        card.transform.DOMove(
//            GameManager.instance.boardMidPoints[playerIndex].position,
//            0.5f
//        );
//         card.transform.DORotate(new Vector3(0, 0, 45), 0.25f).SetEase(Ease.OutQuad).OnComplete(() =>
//        {
//            card.transform.DOScale(Vector3.one * 0.75f, 0.15f).SetEase(Ease.OutSine);
//            card.transform.DORotate(finalRotation, 0.25f).SetEase(Ease.InQuad).OnComplete(() =>
//            {
//                CardEvaluator.AssignCardGroupAndRank(card);
//                CardEvaluator.EvaluateCardValue(card, "Player2", GameManager.instance.trumpCardGroup);
//                TrickManager.instance.AddCardToTrick(card, playerIndex);
//                isPlaye2ServedCard = true;

//                TrickManager.instance.isPlayerServedCard = true;
//            });

//        });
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
//        if (PlayerTurnSystem.instance.currentPlayerIndex != playerIndex)
//            return;
//        if (cardsOnHand.Count == 0) return;

//        Quaternion Trotation = GameManager.instance.boardMidPoints[playerNumber].rotation;
//        Transform targetTransform = GameManager.instance.boardMidPoints[playerNumber];
//        Vector3 finalRotation = targetTransform.rotation.eulerAngles;

//        CardSwipeController cardToPlay = ChooseLegalCard();
//        cardsOnHand.Remove(cardToPlay.gameObject);

//        Transform target = GameManager.instance.boardMidPoints[playerNumber];

//        GameManager.instance.selectedAndServedSecondPlayer = cardToPlay.gameObject;

//        cardToPlay.transform.DOMove(GameManager.instance.boardMidPoints[playerNumber].position, durationTime).SetEase(Ease.OutQuad);
//        cardToPlay.transform.DORotate(new Vector3(0, 0, 0), 0.25f).SetEase(Ease.OutQuad)
//            .OnComplete(() =>
//            {
//                CardEvaluator.AssignCardGroupAndRank(cardToPlay);
//                CardEvaluator.EvaluateCardValue(cardToPlay, "Player2", GameManager.instance.trumpCardGroup);
//                TrickManager.instance.AddCardToTrick(cardToPlay, playerIndex);
//            });
//    }


//    private CardSwipeController ChooseLegalCard2()
//    {
//        CardGroup leadGroup = TrickManager.instance.leadCardGroup;

//        bool hasLead =
//            GameManager.instance.DoesPlayerHaveLeadSuit(playerIndex, leadGroup);


//        if (hasLead)
//        {
//            var sameSuit = cardsOnHand
//                .Select(c => c.GetComponent<CardSwipeController>())
//                .Where(c => c.cardGroup == leadGroup)
//                .ToList();

//            if (sameSuit.Count > 0)
//                return sameSuit[Random.Range(0, sameSuit.Count)];
//        }


//        return cardsOnHand[
//            Random.Range(0, cardsOnHand.Count)
//        ].GetComponent<CardSwipeController>();
//    }




//    private IEnumerator WaitNextTurn()
//    {
//        PlayerTurnSystem.instance.turnCount++;

//        PlayerTurnSystem.instance.turnIndicatorP2.SetActive(false);

//        yield return new WaitForSeconds(1f);

//        if (PlayerTurnSystem.instance.turnCount == 4)
//        {
//            //GameManager.instance.WinLogic();
//            ////isSecondPlayerServed = false;
//            PlayerTurnSystem.instance.turnCount = 0;

//            PlayerTurnSystem.instance.SetTurn(TrickManager.instance.currentPlayerIndex);
//        }
//        else
//        {
//            ////PlayerTurnSystem.instance.NextTurnFunc();
//            //isSecondPlayerServed = false;
//        }
//    }






//    public void CardServingFuncOld(int playerNumber)
//    {
//        if (cardsOnHand == null || cardsOnHand.Count == 0) return;

//        Quaternion Trotation = GameManager.instance.boardMidPoints[playerNumber].rotation;
//        Transform targetTransform = GameManager.instance.boardMidPoints[playerNumber];
//        Vector3 finalRotation = targetTransform.rotation.eulerAngles;
//        //randomThirdPlayerCard = Random.Range(0, cardsOnHand.Count);



//        bool hasLead = TrickManager.instance.currentTrick != null && TrickManager.instance.currentTrick.Count > 0;


//        string trumpString = GameManager.instance.secondTrumpSelectedText != null ? GameManager.instance.secondTrumpSelectedText.text : "";

//        GameObject cardToPlay = null;

//        if (hasLead)
//        {
//            //var leadGroupCards = cardsOnHand.FindAll(c => c.GetComponent<CardSwipeController>().cardGroup == leadGroup);
//            //if (leadGroupCards.Count > 0)
//            //{
//            //    cardToPlay = leadGroupCards[Random.Range(0, leadGroupCards.Count)];
//            //}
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


//        GameManager.instance.selectedAndServedSecondPlayer = cardToPlay;

//        cardToPlay.transform.DOMove(GameManager.instance.boardMidPoints[playerNumber].position, durationTime).SetEase(Ease.OutQuad);
//        cardToPlay.transform.DORotate(new Vector3(0, 0, 45), 0.25f).SetEase(Ease.OutQuad).OnComplete(() =>
//        {
//            cardToPlay.transform.DORotate(finalRotation, 0.25f).SetEase(Ease.InQuad).OnComplete(() =>
//            {
//                //TrickManager.instance.AddCardToTrick(cardToPlay.GetComponent<CardSwipeController>());
//                TrickManager.instance.isPlayer2ServedCard = false;
//                StartCoroutine(WaitNextTurn());
//            });


//            cardToPlay.GetComponent<CardSwipeController>().cardName = 
//                                                        cardToPlay.GetComponent<SpriteRenderer>().sprite.name;

//            CardEvaluator.AssignCardGroupAndRank(cardToPlay.GetComponent<CardSwipeController>());

//            //CardEvaluator.EvaluateCardValue(cardToPlay.GetComponent<CardSwipeController>(), "Player2", GameManager.instance.trumpGroup);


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

public class AiPlayerTwoController : MonoBehaviour
{
    public static event Action OnPlayerTwoServeCard;
    public List<GameObject> cardsOnHand;
    public float durationTime;
    public GameObject selectedCard;
    public int randomThirdPlayerCard, playerIndex;
    public bool isDealAtFirstTime;
    public CardGroup chosenTrump;
    public int chooseBidValue;
    public Text bidText;
    public bool isDealer, isPlaye2ServedCard;
    public bool isBidPass;

    public TrumpGroup southPlayerTrump;


    private void OnEnable()
    {
        if (isDealAtFirstTime)
        {
            PlayerTurnSystem.OnWhoosePlayerTurn += PlayerAsDealerTurn;
        }

    }

    private void OnDisable()
    {
        PlayerTurnSystem.OnWhoosePlayerTurn -= PlayerAsDealerTurn;
    }

    private void PlayerAsDealerTurn(WhoosePlayerTurn playerTurn)
    {
        if (playerTurn == WhoosePlayerTurn.Player3 && PlayerTurnSystem.instance.isSecondAiplayerAreDealer)
        {
            CardServingFunc(1);
        }
    }

    private void Update()
    {
        if (PlayerTurnSystem.instance.is2ndPlayerTurn && PlayerTurnSystem.instance.isSecondAiplayerAreDealer && !TrickManager.instance.isPlayer2ServedCard
            && !TrickManager.instance.isTrickWinned)
        {
            //CardServingFunc(1);
            TrickManager.instance.isPlayer2ServedCard = true;
            PlayerTurnSystem.instance.isSecondAiplayerAreDealer = false;
        }
    }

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

    //    // If the first player passes, second player should definitely bid if they have points
    //    if (playerIndex == 1 && highestBid == 0) // First player passed (bid is 0)
    //    {
    //        // Player 2 should bid 16 if they have points
    //        if (aiPoints > 0)
    //        {
    //            BiddingManager.instance.PlaceBid(playerIndex, 16); // Set the minimum possible bid (16)
    //            bidText.text = "16"; // Update UI with the bid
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

    //    // AI can place a bid higher than the current highest bid but within the allowed range
    //    int bid = Random.Range(minBid, Mathf.Min(maxBid, aiPoints) + 1);

    //    // If AI has enough points to outbid the highest bid, it will bid higher
    //    if (aiPoints >= highestBid)
    //    {
    //        bid = Mathf.Max(bid, highestBid + 1); // Raise the bid above the highest bid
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
            // [DISABLED] BiddingManager.instance.PlaceBid(index, 0); // pass
            bidText.text = "Pass";
            isBidPass = true;
            return;
        }


        if (minBid > 17)
        {
            // [DISABLED] BiddingManager.instance.PlaceBid(index, 0);
            bidText.text = "Pass";
            isBidPass = true;
            return;
        }

        // [DISABLED] Bidding now handled by BiddingManager
        {
            int bid = Random.Range(minBid, maxBid + 1);
            bidText.text = bid.ToString();
            isBidPass = false;
            Debug.Log("AI " + index + " deciding bid");
        }

    }




    public void DecideTrumpFor29() /// player er kache koyta power card ache , jack , nine , A eisob card gula boro rank er card 
    {
        int trumpRange = Random.Range(0, 5);

        if (trumpRange == 0)
        {
            southPlayerTrump = TrumpGroup.Spade;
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
            southPlayerTrump = TrumpGroup.Club;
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
            southPlayerTrump = TrumpGroup.Diamond;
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
            southPlayerTrump = TrumpGroup.Heart;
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
        //    southPlayerTrump = TrumpGroup.Joker;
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
        //    southPlayerTrump = TrumpGroup.Seventh;
        //    GameManager.instance.trumpText29.text = "7";

        //    GameManager.instance.clubSelectedCardSprite.SetActive(false);
        //    GameManager.instance.spadeSelectedCardSprite.SetActive(false);
        //    GameManager.instance.diamondSelectedCardSprite.SetActive(false);
        //    GameManager.instance.heartSelectedCardSprite.SetActive(false);
        //    GameManager.instance.jokerSelectedCardSprite.SetActive(false);
        //    GameManager.instance.seventhSelectedCardSprite.SetActive(true);
        //}

    }



    public void PlayTurn()
    {
        CardServingFunc(playerIndex);
    }

    public void CardServingFunc(int playerIndex)
    {
        if (isPlaye2ServedCard) return;
        CardSwipeController card = ChooseLegalCard();
        cardsOnHand.Remove(card.gameObject);
        GameManager.instance.selectedAndServedSecondPlayer = card.gameObject;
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
                CardEvaluator.EvaluateCardValue(card, "Player2", GameManager.instance.trumpCardGroup);
                TrickManager.instance.AddCardToTrick(card, playerIndex);
                isPlaye2ServedCard = true;

                TrickManager.instance.isPlayerServedCard = true;
            });

        });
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
        if (PlayerTurnSystem.instance.currentPlayerIndex != playerIndex)
            return;
        if (cardsOnHand.Count == 0) return;

        Quaternion Trotation = GameManager.instance.boardMidPoints[playerNumber].rotation;
        Transform targetTransform = GameManager.instance.boardMidPoints[playerNumber];
        Vector3 finalRotation = targetTransform.rotation.eulerAngles;

        CardSwipeController cardToPlay = ChooseLegalCard();
        cardsOnHand.Remove(cardToPlay.gameObject);

        Transform target = GameManager.instance.boardMidPoints[playerNumber];

        GameManager.instance.selectedAndServedSecondPlayer = cardToPlay.gameObject;

        cardToPlay.transform.DOMove(GameManager.instance.boardMidPoints[playerNumber].position, durationTime).SetEase(Ease.OutQuad);
        cardToPlay.transform.DORotate(new Vector3(0, 0, 0), 0.25f).SetEase(Ease.OutQuad)
            .OnComplete(() =>
            {
                CardEvaluator.AssignCardGroupAndRank(cardToPlay);
                CardEvaluator.EvaluateCardValue(cardToPlay, "Player2", GameManager.instance.trumpCardGroup);
                TrickManager.instance.AddCardToTrick(cardToPlay, playerIndex);
            });
    }


    private CardSwipeController ChooseLegalCard2()
    {
        CardGroup leadGroup = TrickManager.instance.leadCardGroup;

        bool hasLead =
            GameManager.instance.DoesPlayerHaveLeadSuit(playerIndex, leadGroup);


        if (hasLead)
        {
            var sameSuit = cardsOnHand
                .Select(c => c.GetComponent<CardSwipeController>())
                .Where(c => c.cardGroup == leadGroup)
                .ToList();

            if (sameSuit.Count > 0)
                return sameSuit[Random.Range(0, sameSuit.Count)];
        }


        return cardsOnHand[
            Random.Range(0, cardsOnHand.Count)
        ].GetComponent<CardSwipeController>();
    }




    private IEnumerator WaitNextTurn()
    {
        PlayerTurnSystem.instance.turnCount++;

        PlayerTurnSystem.instance.turnIndicatorP2.SetActive(false);

        yield return new WaitForSeconds(1f);

        if (PlayerTurnSystem.instance.turnCount == 4)
        {
            //GameManager.instance.WinLogic();
            ////isSecondPlayerServed = false;
            PlayerTurnSystem.instance.turnCount = 0;

            PlayerTurnSystem.instance.SetTurn(TrickManager.instance.currentPlayerIndex);
        }
        else
        {
            ////PlayerTurnSystem.instance.NextTurnFunc();
            //isSecondPlayerServed = false;
        }
    }






    public void CardServingFuncOld(int playerNumber)
    {
        if (cardsOnHand == null || cardsOnHand.Count == 0) return;

        Quaternion Trotation = GameManager.instance.boardMidPoints[playerNumber].rotation;
        Transform targetTransform = GameManager.instance.boardMidPoints[playerNumber];
        Vector3 finalRotation = targetTransform.rotation.eulerAngles;
        //randomThirdPlayerCard = Random.Range(0, cardsOnHand.Count);



        bool hasLead = TrickManager.instance.currentTrick != null && TrickManager.instance.currentTrick.Count > 0;


        string trumpString = GameManager.instance.secondTrumpSelectedText != null ? GameManager.instance.secondTrumpSelectedText.text : "";

        GameObject cardToPlay = null;

        if (hasLead)
        {
            //var leadGroupCards = cardsOnHand.FindAll(c => c.GetComponent<CardSwipeController>().cardGroup == leadGroup);
            //if (leadGroupCards.Count > 0)
            //{
            //    cardToPlay = leadGroupCards[Random.Range(0, leadGroupCards.Count)];
            //}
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


        GameManager.instance.selectedAndServedSecondPlayer = cardToPlay;

        cardToPlay.transform.DOMove(GameManager.instance.boardMidPoints[playerNumber].position, durationTime).SetEase(Ease.OutQuad);
        cardToPlay.transform.DORotate(new Vector3(0, 0, 45), 0.25f).SetEase(Ease.OutQuad).OnComplete(() =>
        {
            cardToPlay.transform.DORotate(finalRotation, 0.25f).SetEase(Ease.InQuad).OnComplete(() =>
            {
                //TrickManager.instance.AddCardToTrick(cardToPlay.GetComponent<CardSwipeController>());
                TrickManager.instance.isPlayer2ServedCard = false;
                StartCoroutine(WaitNextTurn());
            });


            cardToPlay.GetComponent<CardSwipeController>().cardName =
                                                        cardToPlay.GetComponent<SpriteRenderer>().sprite.name;

            CardEvaluator.AssignCardGroupAndRank(cardToPlay.GetComponent<CardSwipeController>());

            //CardEvaluator.EvaluateCardValue(cardToPlay.GetComponent<CardSwipeController>(), "Player2", GameManager.instance.trumpGroup);


        });
    }




    public void GetLeadCard()
    {
        PlayerTurnSystem.instance.leadCardText.text = cardsOnHand[randomThirdPlayerCard].gameObject.GetComponent<CardSwipeController>().cardNameByGroup;
        GameManager.instance.player4CardNumber = cardsOnHand[randomThirdPlayerCard].gameObject.GetComponent<CardSwipeController>().playerCardNumber;
    }


}
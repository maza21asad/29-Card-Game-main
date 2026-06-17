//using System;
//using DG.Tweening;
//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using Random = UnityEngine.Random;
//using System.Linq;
//using UnityEngine.UI;
//using Unity.Properties;


//public enum ChooseAiPlayer
//{
//    Player_2,
//    Player_3,
//    Player_4,
//}

//public class AiPlayerController : MonoBehaviour
//{
//    public static event Action OnServedCard;
//    public ChooseAiPlayer chooseAiPlayer;
//    public List<GameObject> cardsOnHand;
//    public float durationTime;
//    public bool isPlayerFourTurn;
//    public int randomThirdPlayerCard, playerIndex;
//    public GameObject selectedCard;
//    public GameObject turnIndicator;

//    public Text trumpCardText;
//    public TrumpGroup northPlayerTrump;
//    public Text bidText;
//    public bool isBidPass;
//    public bool isDealer, isPlayer4ServedCard;

//    public int heartGroupCount, diamondGroupCount, clubGroupCount, spadeGroupCount;
//    public bool isHeartGroupFind, isdiamondGroupFind, isClubGroupFind, isSpadeGroupFind;


//    private void OnEnable()
//    {
//        PlayerTurnSystem.OnWhoosePlayerTurn += ServeAiPlayerCard;
//    }

//    private void OnDisable()
//    {
//        PlayerTurnSystem.OnWhoosePlayerTurn -= ServeAiPlayerCard;
//    }

//    private void ServeAiPlayerCard(WhoosePlayerTurn playerTurn)
//    {
//        if(playerTurn == WhoosePlayerTurn.Player4 && PlayerTurnSystem.instance.isFourthAiplayerAreDealer && !TrickManager.instance.isPlayer4ServedCard)
//        {
//            CardServingFunc(3);
//            TrickManager.instance.isPlayer4ServedCard = true;
//        }
//    }

//    private void Update()
//    {
//        if (PlayerTurnSystem.instance.is4thPlayerTurn && PlayerTurnSystem.instance.isFourthAiplayerAreDealer && !TrickManager.instance.isPlayer4ServedCard
//            && !TrickManager.instance.isTrickWinned)
//        {
//            //CardServingFunc(3);
//            TrickManager.instance.isPlayer4ServedCard = true;
//            PlayerTurnSystem.instance.isFourthAiplayerAreDealer = false;
//        }

//        Invoke("CardGroupCountFunc", 7);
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

//    //    int bid = 0;

//    //    // If Player 4 has enough points, they can either outbid or pass
//    //    if (playerIndex == 3 && highestBid > 0)
//    //    {
//    //        if (aiPoints >= highestBid)
//    //        {
//    //            bid = Mathf.Max(highestBid + 1, aiPoints); // Raise the bid above the highest bid if AI has enough points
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


//        if (minBid > 19)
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


//    public void CardGroupCountFunc()
//    {
//        for (int i = 0; i < 5; i++)
//        {
//            if (cardsOnHand[i].GetComponent<CardSwipeController>().cardGroup == CardGroup.Heart && !isHeartGroupFind)
//            {
//                heartGroupCount++;
//                //isHeartGroupFind = true;
//            }
//            else if(cardsOnHand[i].GetComponent<CardSwipeController>().cardGroup == CardGroup.Diamond && !isdiamondGroupFind)
//            {
//                diamondGroupCount++;
//                //isdiamondGroupFind = true;
//            }
//            else if (cardsOnHand[i].GetComponent<CardSwipeController>().cardGroup == CardGroup.Spade && !isSpadeGroupFind)
//            {
//                spadeGroupCount++;
//                //isSpadeGroupFind = true;
//            }
//            else if (cardsOnHand[i].GetComponent<CardSwipeController>().cardGroup == CardGroup.Club && !isClubGroupFind)
//            {
//                clubGroupCount++;
//                //isClubGroupFind = true;
//            }
//        }

//    }


//    public void DecideTrumpFor29()
//    {
//        //int trumpRange = Random.Range(0, 5);
//        int trumpRange = Random.Range(0, 4);

//        if (trumpRange == 0)
//        {
//            northPlayerTrump = TrumpGroup.Spade;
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
//            northPlayerTrump = TrumpGroup.Club;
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
//            northPlayerTrump = TrumpGroup.Diamond;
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
//            northPlayerTrump = TrumpGroup.Heart;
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
//        //    northPlayerTrump = TrumpGroup.Joker;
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
//        //    northPlayerTrump = TrumpGroup.Seventh;
//        //    GameManager.instance.trumpText29.text = "7";

//        //    GameManager.instance.clubSelectedCardSprite.SetActive(false);
//        //    GameManager.instance.spadeSelectedCardSprite.SetActive(false);
//        //    GameManager.instance.diamondSelectedCardSprite.SetActive(false);
//        //    GameManager.instance.heartSelectedCardSprite.SetActive(false);
//        //    GameManager.instance.jokerSelectedCardSprite.SetActive(false);
//        //    GameManager.instance.seventhSelectedCardSprite.SetActive(true);
//        //}
//    }



//    public void DecideTrump()
//    {
//        Dictionary<CardGroup, int> suitCount = new Dictionary<CardGroup, int>();

//        foreach (var card in cardsOnHand) 
//        {
//            if (!suitCount.ContainsKey(card.GetComponent<CardSwipeController>().cardGroup))
//                suitCount[card.GetComponent<CardSwipeController>().cardGroup] = 0;
//            suitCount[card.GetComponent<CardSwipeController>().cardGroup]++;
//        }

//        CardGroup chosenTrump = suitCount.OrderByDescending(x => x.Value).First().Key;

//        GameManager.instance.secondTrumpSelectedText.text = chosenTrump.ToString();

//    }


//    public CardGroup DecideTrumpSuit(CardGroup proposedSuit, bool isFirstRound)
//    {

//        int proposedCount = CountCardsOfGroup(proposedSuit);

//        if (isFirstRound)
//        {
//            if (proposedCount >= 2)
//            {
//                return proposedSuit;
//            }
//            else
//            {
//                return CardGroup.None;
//            }
//        }
//        else
//        {
//            Dictionary<CardGroup, int> suitCounts = CountAllSuits();

//            CardGroup bestSuit = CardGroup.None;
//            int maxCount = 0;

//            foreach (var kvp in suitCounts)
//            {
//                if (kvp.Key == proposedSuit) continue; 
//                if (kvp.Value > maxCount)
//                {
//                    maxCount = kvp.Value;
//                    bestSuit = kvp.Key;
//                }
//            }

//            if (maxCount >= 2) 
//            {
//                return bestSuit;
//            }
//            else
//            {
//                return CardGroup.None;
//            }
//        }
//    }

//    private int CountCardsOfGroup(CardGroup group)
//    {
//        int count = 0;
//        foreach (var card in cardsOnHand)
//        {
//            CardSwipeController c = card.GetComponent<CardSwipeController>();
//            if (c.cardGroup == group)
//                count++;
//        }
//        return count;
//    }

//    private Dictionary<CardGroup, int> CountAllSuits()
//    {
//        Dictionary<CardGroup, int> dict = new Dictionary<CardGroup, int>();
//        foreach (CardGroup g in System.Enum.GetValues(typeof(CardGroup)))
//            dict[g] = 0;

//        foreach (var card in cardsOnHand)
//        {
//            CardSwipeController c = card.GetComponent<CardSwipeController>();
//            dict[c.cardGroup]++;
//        }
//        return dict;
//    }


//    public void PlayTurn()
//    {
//        CardServingFunc(playerIndex);
//    }

//    public void CardServingFunc(int playerIndex)
//    {
//        if (isPlayer4ServedCard) return;
//        CardSwipeController card = ChooseLegalCard();
//        cardsOnHand.Remove(card.gameObject);
//        GameManager.instance.selectedAndServedFourthPlayer = card.gameObject;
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
//                CardEvaluator.EvaluateCardValue(card, "Player4", GameManager.instance.trumpCardGroup);
//                TrickManager.instance.AddCardToTrick(card, playerIndex);
//                isPlayer4ServedCard = true;

//                TrickManager.instance.isPlayerServedCard = true;
//            });

//        });

//        //card.transform.DOMove(
//        //    GameManager.instance.boardMidPoints[playerIndex].position,
//        //    0.5f
//        //).OnComplete(() =>
//        //{
//        //    CardEvaluator.AssignCardGroupAndRank(card);
//        //    CardEvaluator.EvaluateCardValue(card, "Player4", GameManager.instance.trumpCardGroup);
//        //    TrickManager.instance.AddCardToTrick(card, playerIndex);
//        //    isPlayer4ServedCard = true;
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

//        GameManager.instance.selectedAndServedFourthPlayer = cardToPlay.gameObject;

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

//                TrickManager.instance.isPlayer4ServedCard = false;
//                //StartCoroutine(WaitNextTurn());
//            });
//    }


//    private IEnumerator WaitNextTurn()
//    {
//        PlayerTurnSystem.instance.turnCount++;

//        PlayerTurnSystem.instance.turnIndicatorP4.SetActive(false);

//        yield return new WaitForSeconds(1f);

//        if (PlayerTurnSystem.instance.turnCount == 4)
//        {

//            //isPlayerServedCard = false;
//            PlayerTurnSystem.instance.turnCount = 0;

//            PlayerTurnSystem.instance.SetTurn(TrickManager.instance.currentPlayerIndex);

//            turnIndicator.SetActive(true);
//        }
//        else
//        {
//            Debug.Log("Next turn pl 1 , it 4");
//        }
//    }


//    private GameObject ChooseLegalCard2()
//    {

//        CardGroup leadGroup = TrickManager.instance.leadCardGroup;
//        bool hasLead = GameManager.instance.DoesPlayerHaveLeadSuit(2, leadGroup);

//        // 1. Must follow lead suit if possible
//        if (hasLead)
//        {
//            var sameSuit = cardsOnHand
//                .Where(c => c.GetComponent<CardSwipeController>().cardGroup == leadGroup)
//                .ToList();

//            if (sameSuit.Count > 0)
//                return sameSuit[Random.Range(0, sameSuit.Count)];
//        }

//        // 2. Otherwise play any card (random for now)
//        return cardsOnHand[Random.Range(0, cardsOnHand.Count)];
//    }




//    public void CardServingFuncOld(int playerNumber)
//    {
//        if (cardsOnHand == null || cardsOnHand.Count == 0) return;

//        Quaternion Trotation = GameManager.instance.boardMidPoints[playerNumber].rotation;
//        Transform targetTransform = GameManager.instance.boardMidPoints[playerNumber];
//        Vector3 finalRotation = targetTransform.rotation.eulerAngles;

//        bool hasLead = TrickManager.instance.currentTrick != null && TrickManager.instance.currentTrick.Count > 0;
//        CardGroup leadGroup = hasLead ? TrickManager.instance.leadCardGroup : CardGroup.Spade; 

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

//        GameManager.instance.selectedAndServedFourthPlayer = cardToPlay;

//        cardToPlay.transform.DOMove(GameManager.instance.boardMidPoints[playerNumber].position, durationTime).SetEase(Ease.OutQuad);

//        cardToPlay.transform.DORotate(new Vector3(0, 0, 45), 0.25f).SetEase(Ease.OutQuad).OnComplete(() =>
//        {
//            cardToPlay.transform.DORotate(finalRotation, 0.25f).SetEase(Ease.InQuad).OnComplete(() =>
//            {
//                //TrickManager.instance.AddCardToTrick(cardToPlay.GetComponent<CardSwipeController>());
//                TrickManager.instance.isPlayer4ServedCard = false;
//                StartCoroutine(WaitNextTurn());
//            });

//             PlayerTurnSystem.instance.isDealerPlayerServedTheCard = true;

//            cardToPlay.GetComponent<CardSwipeController>().cardName = 
//                                            cardToPlay.GetComponent<SpriteRenderer>().sprite.name;


//            CardEvaluator.AssignCardGroupAndRank(cardToPlay.GetComponent<CardSwipeController>());
//            //CardEvaluator.EvaluateCardValue(cardToPlay.GetComponent<CardSwipeController>(), "Player4" , GameManager.instance.trumpGroup);
//        });
//    }




//    public void GetLeadCard()
//    {
//        PlayerTurnSystem.instance.leadCardText.text = cardsOnHand[randomThirdPlayerCard].gameObject.GetComponent<CardSwipeController>().cardNameByGroup;
//        GameManager.instance.player4CardNumber = cardsOnHand[randomThirdPlayerCard].gameObject.GetComponent<CardSwipeController>().playerCardNumber;
//    }


//}


using System;
using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;
using System.Linq;
using UnityEngine.UI;
using Unity.Properties;


public enum ChooseAiPlayer
{
    Player_2,
    Player_3,
    Player_4,
}

public class AiPlayerController : MonoBehaviour
{
    public static event Action OnServedCard;
    public ChooseAiPlayer chooseAiPlayer;
    public List<GameObject> cardsOnHand;
    public float durationTime;
    public bool isPlayerFourTurn;
    public int randomThirdPlayerCard, playerIndex;
    public GameObject selectedCard;
    public GameObject turnIndicator;

    public Text trumpCardText;
    public TrumpGroup northPlayerTrump;
    public Text bidText;
    public bool isBidPass;
    public bool isDealer, isPlayer4ServedCard;

    public int heartGroupCount, diamondGroupCount, clubGroupCount, spadeGroupCount;
    public bool isHeartGroupFind, isdiamondGroupFind, isClubGroupFind, isSpadeGroupFind;


    private void OnEnable()
    {
        PlayerTurnSystem.OnWhoosePlayerTurn += ServeAiPlayerCard;
    }

    private void OnDisable()
    {
        PlayerTurnSystem.OnWhoosePlayerTurn -= ServeAiPlayerCard;
    }

    private void ServeAiPlayerCard(WhoosePlayerTurn playerTurn)
    {
        if (playerTurn == WhoosePlayerTurn.Player4 && PlayerTurnSystem.instance.isFourthAiplayerAreDealer && !TrickManager.instance.isPlayer4ServedCard)
        {
            CardServingFunc(3);
            TrickManager.instance.isPlayer4ServedCard = true;
        }
    }

    private void Update()
    {
        if (PlayerTurnSystem.instance.is4thPlayerTurn && PlayerTurnSystem.instance.isFourthAiplayerAreDealer && !TrickManager.instance.isPlayer4ServedCard
            && !TrickManager.instance.isTrickWinned)
        {
            //CardServingFunc(3);
            TrickManager.instance.isPlayer4ServedCard = true;
            PlayerTurnSystem.instance.isFourthAiplayerAreDealer = false;
        }

        Invoke("CardGroupCountFunc", 7);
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

    //    int bid = 0;

    //    // If Player 4 has enough points, they can either outbid or pass
    //    if (playerIndex == 3 && highestBid > 0)
    //    {
    //        if (aiPoints >= highestBid)
    //        {
    //            bid = Mathf.Max(highestBid + 1, aiPoints); // Raise the bid above the highest bid if AI has enough points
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


        if (minBid > 19)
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


    public void CardGroupCountFunc()
    {
        for (int i = 0; i < 5; i++)
        {
            if (cardsOnHand[i].GetComponent<CardSwipeController>().cardGroup == CardGroup.Heart && !isHeartGroupFind)
            {
                heartGroupCount++;
                //isHeartGroupFind = true;
            }
            else if (cardsOnHand[i].GetComponent<CardSwipeController>().cardGroup == CardGroup.Diamond && !isdiamondGroupFind)
            {
                diamondGroupCount++;
                //isdiamondGroupFind = true;
            }
            else if (cardsOnHand[i].GetComponent<CardSwipeController>().cardGroup == CardGroup.Spade && !isSpadeGroupFind)
            {
                spadeGroupCount++;
                //isSpadeGroupFind = true;
            }
            else if (cardsOnHand[i].GetComponent<CardSwipeController>().cardGroup == CardGroup.Club && !isClubGroupFind)
            {
                clubGroupCount++;
                //isClubGroupFind = true;
            }
        }

    }


    public void DecideTrumpFor29()
    {
        int trumpRange = Random.Range(0, 5);

        if (trumpRange == 0)
        {
            northPlayerTrump = TrumpGroup.Spade;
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
            northPlayerTrump = TrumpGroup.Club;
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
            northPlayerTrump = TrumpGroup.Diamond;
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
            northPlayerTrump = TrumpGroup.Heart;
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
        //    northPlayerTrump = TrumpGroup.Joker;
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
        //    northPlayerTrump = TrumpGroup.Seventh;
        //    GameManager.instance.trumpText29.text = "7";

        //    GameManager.instance.clubSelectedCardSprite.SetActive(false);
        //    GameManager.instance.spadeSelectedCardSprite.SetActive(false);
        //    GameManager.instance.diamondSelectedCardSprite.SetActive(false);
        //    GameManager.instance.heartSelectedCardSprite.SetActive(false);
        //    GameManager.instance.jokerSelectedCardSprite.SetActive(false);
        //    GameManager.instance.seventhSelectedCardSprite.SetActive(true);
        //}
    }



    public void DecideTrump()
    {
        Dictionary<CardGroup, int> suitCount = new Dictionary<CardGroup, int>();

        foreach (var card in cardsOnHand)
        {
            if (!suitCount.ContainsKey(card.GetComponent<CardSwipeController>().cardGroup))
                suitCount[card.GetComponent<CardSwipeController>().cardGroup] = 0;
            suitCount[card.GetComponent<CardSwipeController>().cardGroup]++;
        }

        CardGroup chosenTrump = suitCount.OrderByDescending(x => x.Value).First().Key;

        GameManager.instance.secondTrumpSelectedText.text = chosenTrump.ToString();

    }


    public CardGroup DecideTrumpSuit(CardGroup proposedSuit, bool isFirstRound)
    {

        int proposedCount = CountCardsOfGroup(proposedSuit);

        if (isFirstRound)
        {
            if (proposedCount >= 2)
            {
                return proposedSuit;
            }
            else
            {
                return CardGroup.None;
            }
        }
        else
        {
            Dictionary<CardGroup, int> suitCounts = CountAllSuits();

            CardGroup bestSuit = CardGroup.None;
            int maxCount = 0;

            foreach (var kvp in suitCounts)
            {
                if (kvp.Key == proposedSuit) continue;
                if (kvp.Value > maxCount)
                {
                    maxCount = kvp.Value;
                    bestSuit = kvp.Key;
                }
            }

            if (maxCount >= 2)
            {
                return bestSuit;
            }
            else
            {
                return CardGroup.None;
            }
        }
    }

    private int CountCardsOfGroup(CardGroup group)
    {
        int count = 0;
        foreach (var card in cardsOnHand)
        {
            CardSwipeController c = card.GetComponent<CardSwipeController>();
            if (c.cardGroup == group)
                count++;
        }
        return count;
    }

    private Dictionary<CardGroup, int> CountAllSuits()
    {
        Dictionary<CardGroup, int> dict = new Dictionary<CardGroup, int>();
        foreach (CardGroup g in System.Enum.GetValues(typeof(CardGroup)))
            dict[g] = 0;

        foreach (var card in cardsOnHand)
        {
            CardSwipeController c = card.GetComponent<CardSwipeController>();
            dict[c.cardGroup]++;
        }
        return dict;
    }


    public void PlayTurn()
    {
        CardServingFunc(playerIndex);
    }

    public void CardServingFunc(int playerIndex)
    {
        if (isPlayer4ServedCard) return;
        CardSwipeController card = ChooseLegalCard();
        cardsOnHand.Remove(card.gameObject);
        GameManager.instance.selectedAndServedFourthPlayer = card.gameObject;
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
                CardEvaluator.EvaluateCardValue(card, "Player4", GameManager.instance.trumpCardGroup);
                TrickManager.instance.AddCardToTrick(card, playerIndex);
                isPlayer4ServedCard = true;

                TrickManager.instance.isPlayerServedCard = true;
            });

        });

        //card.transform.DOMove(
        //    GameManager.instance.boardMidPoints[playerIndex].position,
        //    0.5f
        //).OnComplete(() =>
        //{
        //    CardEvaluator.AssignCardGroupAndRank(card);
        //    CardEvaluator.EvaluateCardValue(card, "Player4", GameManager.instance.trumpCardGroup);
        //    TrickManager.instance.AddCardToTrick(card, playerIndex);
        //    isPlayer4ServedCard = true;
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

        GameManager.instance.selectedAndServedFourthPlayer = cardToPlay.gameObject;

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

                TrickManager.instance.isPlayer4ServedCard = false;
                //StartCoroutine(WaitNextTurn());
            });
    }


    private IEnumerator WaitNextTurn()
    {
        PlayerTurnSystem.instance.turnCount++;

        PlayerTurnSystem.instance.turnIndicatorP4.SetActive(false);

        yield return new WaitForSeconds(1f);

        if (PlayerTurnSystem.instance.turnCount == 4)
        {

            //isPlayerServedCard = false;
            PlayerTurnSystem.instance.turnCount = 0;

            PlayerTurnSystem.instance.SetTurn(TrickManager.instance.currentPlayerIndex);

            turnIndicator.SetActive(true);
        }
        else
        {
            Debug.Log("Next turn pl 1 , it 4");
        }
    }


    private GameObject ChooseLegalCard2()
    {

        CardGroup leadGroup = TrickManager.instance.leadCardGroup;
        bool hasLead = GameManager.instance.DoesPlayerHaveLeadSuit(2, leadGroup);

        // 1. Must follow lead suit if possible
        if (hasLead)
        {
            var sameSuit = cardsOnHand
                .Where(c => c.GetComponent<CardSwipeController>().cardGroup == leadGroup)
                .ToList();

            if (sameSuit.Count > 0)
                return sameSuit[Random.Range(0, sameSuit.Count)];
        }

        // 2. Otherwise play any card (random for now)
        return cardsOnHand[Random.Range(0, cardsOnHand.Count)];
    }




    public void CardServingFuncOld(int playerNumber)
    {
        if (cardsOnHand == null || cardsOnHand.Count == 0) return;

        Quaternion Trotation = GameManager.instance.boardMidPoints[playerNumber].rotation;
        Transform targetTransform = GameManager.instance.boardMidPoints[playerNumber];
        Vector3 finalRotation = targetTransform.rotation.eulerAngles;

        bool hasLead = TrickManager.instance.currentTrick != null && TrickManager.instance.currentTrick.Count > 0;
        CardGroup leadGroup = hasLead ? TrickManager.instance.leadCardGroup : CardGroup.Spade;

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

        GameManager.instance.selectedAndServedFourthPlayer = cardToPlay;

        cardToPlay.transform.DOMove(GameManager.instance.boardMidPoints[playerNumber].position, durationTime).SetEase(Ease.OutQuad);

        cardToPlay.transform.DORotate(new Vector3(0, 0, 45), 0.25f).SetEase(Ease.OutQuad).OnComplete(() =>
        {
            cardToPlay.transform.DORotate(finalRotation, 0.25f).SetEase(Ease.InQuad).OnComplete(() =>
            {
                //TrickManager.instance.AddCardToTrick(cardToPlay.GetComponent<CardSwipeController>());
                TrickManager.instance.isPlayer4ServedCard = false;
                StartCoroutine(WaitNextTurn());
            });

            PlayerTurnSystem.instance.isDealerPlayerServedTheCard = true;

            cardToPlay.GetComponent<CardSwipeController>().cardName =
                                            cardToPlay.GetComponent<SpriteRenderer>().sprite.name;


            CardEvaluator.AssignCardGroupAndRank(cardToPlay.GetComponent<CardSwipeController>());
            //CardEvaluator.EvaluateCardValue(cardToPlay.GetComponent<CardSwipeController>(), "Player4" , GameManager.instance.trumpGroup);
        });
    }




    public void GetLeadCard()
    {
        PlayerTurnSystem.instance.leadCardText.text = cardsOnHand[randomThirdPlayerCard].gameObject.GetComponent<CardSwipeController>().cardNameByGroup;
        GameManager.instance.player4CardNumber = cardsOnHand[randomThirdPlayerCard].gameObject.GetComponent<CardSwipeController>().playerCardNumber;
    }


}

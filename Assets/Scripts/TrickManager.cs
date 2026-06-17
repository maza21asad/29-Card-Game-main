using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TrickManager : MonoBehaviour
{
    public static TrickManager instance;

    public List<CardSwipeController> currentTrick = new List<CardSwipeController>();

    public CardGroup leadCardGroup;
    public bool isLeadSet, isPlayer4ServedCard, isPlayer3ServedCard, isPlayer2ServedCard;
    public bool isTrickWinned;

    public int leadPlayerIndex, trickCount, leadCardOwnerIndex;
    public int currentPlayerIndex = 0; // 0 = Player1, 1 = Player2 ...

    public bool isPlayerServedCard = false;


    private void Awake()
    {
        if (instance == null)
            instance = this;
    }


    public void AddCardToTrickOll(CardSwipeController card, int playerIndex)
    {
        if (!isLeadSet)
        {
            leadCardGroup = card.cardGroup;
            leadPlayerIndex = playerIndex;
            isLeadSet = true;
        }

        card.ownerIndex = playerIndex;
        currentTrick.Add(card);

        currentPlayerIndex = (playerIndex + 1) % 4; // পরবর্তী player এর turn set

        if (currentTrick.Count == 4)
            StartCoroutine(EvaluateTrick());
    }


    public void AddCardToTrick4(CardSwipeController card, int playerIndex)
    {
        if (!isLeadSet)
        {
            leadCardGroup = card.cardGroup;
            isLeadSet = true;
        }

        card.ownerIndex = playerIndex;
        currentTrick.Add(card);

        // 🔴 এখানেই decision
        if (currentTrick.Count == 4)
        {
            StartCoroutine(EvaluateTrick());
        }
        else
        {
            PlayerTurnSystem.instance.OnPlayerFinishedTurn();
        }
    }




    public void AddCardToTrick(CardSwipeController card, int playerIndex)
    {

        if (!isLeadSet)
        {
            leadCardGroup = card.cardGroup;
            leadCardOwnerIndex = playerIndex;
            isLeadSet = true;
        }


        card.ownerIndex = playerIndex;


        currentTrick.Add(card);


        if (currentTrick.Count < 4)
        {
            PlayerTurnSystem.instance.OnPlayerFinishedTurn();
        }
        else
        {
            trickCount++;
            FinishTrick();
        }
    }

    /// <summary>
    /// Call this IMMEDIATELY when a card starts being played
    /// (before animation finishes) so AI players can read
    /// the lead suit correctly when deciding which card to play.
    /// </summary>
    public void SetLeadCardImmediately(CardSwipeController card, int playerIndex)
    {
        if (!isLeadSet && card != null)
        {
            if (card.cardGroup == CardGroup.None)
                CardEvaluator.AssignCardGroupAndRank(card);

            leadCardGroup = card.cardGroup;
            leadCardOwnerIndex = playerIndex;
            isLeadSet = true;
            Debug.Log($"[TrickManager] Lead set immediately: {leadCardGroup} by P{playerIndex + 1}");
        }
    }

    private void FinishTrick()
    {

        int winnerIndex = DetermineTrickWinner();
        GameManager.instance.OnTrickFinished(winnerIndex);
        ResetTrick();
        PlayerTurnSystem.instance.SetTurn(winnerIndex);
        PlayerController1.instance.hasLead = false;      // New added %
        isPlayerServedCard = false;                     // New added %


        //int winnerIndex = DetermineTrickWinner();


        //GameManager.instance.OnTrickFinished(winnerIndex);


        //ResetTrick();
    }


    private int DetermineTrickWinner()
    {
        CardSwipeController winningCard = null;


        var trumpCards = currentTrick
            .Where(c => c.isItTrumpCard)
            .ToList();

        if (trumpCards.Count > 0)
        {

            winningCard = trumpCards[0];
            foreach (var card in trumpCards)
            {
                if (card.playerCardNumber > winningCard.playerCardNumber)
                    winningCard = card;
                Debug.Log("Trump card Winner : " + trumpCards);
            }
            Debug.Log("Trump card Lead");
        }
        else
        {

            var leadSuitCards = currentTrick
                .Where(c => c.cardGroup == leadCardGroup)
                .ToList();

            winningCard = leadSuitCards[0];
            foreach (var card in leadSuitCards)
            {
                if (card.playerCardNumber > winningCard.playerCardNumber)
                    winningCard = card;
                Debug.Log("Lead card Winner : " + leadSuitCards);
            }
        }

        return winningCard.ownerIndex;
    }


    private int DetermineTrickWinner2()
    {

        CardSwipeController winningCard = currentTrick[0];

        foreach (var card in currentTrick)
        {
            winningCard = CompareCards(winningCard, card);
        }

        return winningCard.ownerIndex;
    }

    private CardSwipeController CompareCards(CardSwipeController cardA, CardSwipeController cardB)
    {

        if (cardB.isItTrumpCard && !cardA.isItTrumpCard)
            return cardB;

        if (cardA.isItTrumpCard && cardB.isItTrumpCard)
            return (cardB.cardRank > cardA.cardRank) ? cardB : cardA;

        if (cardB.cardGroup == leadCardGroup && cardA.cardGroup != leadCardGroup)
            return cardB;

        if (cardA.cardGroup == leadCardGroup && cardB.cardGroup == leadCardGroup)
            return (cardB.cardRank > cardA.cardRank) ? cardB : cardA;

        return cardA;
    }

    private void ResetTrick()
    {
        currentTrick.Clear();
        isLeadSet = false;
        leadCardGroup = CardGroup.None;
    }




    private IEnumerator EvaluateTrick()
    {
        yield return new WaitForSeconds(0.5f);

        int winner =
            CardEvaluator.FindTrickWinner(
                currentTrick,
                leadCardGroup,
                GameManager.instance.trumpCardGroup
            );


        GameManager.instance.OnTrickFinished(winner);

        yield return new WaitForSeconds(1f);

        ResetTrick(winner);
    }


    private void ResetTrick(int winnerIndex)
    {
        currentTrick.Clear();
        isLeadSet = false;


        PlayerTurnSystem.instance.SetTurn(winnerIndex);
    }


    private void FinishTrick1()
    {
        int winnerIndex = DetermineTrickWinner();
        GameManager.instance.OnTrickFinished(winnerIndex);
        currentTrick.Clear();
    }

    private int DetermineTrickWinner1()
    {
        CardSwipeController winningCard = currentTrick[0];
        int winnerIndex = winningCard.ownerIndex;

        foreach (var card in currentTrick)
        {

            if (card.isItTrumpCard)
            {
                if (!winningCard.isItTrumpCard || card.playerCardNumber > winningCard.playerCardNumber)
                {
                    winningCard = card;
                    winnerIndex = card.ownerIndex;
                }
            }
            else
            {

                if (!winningCard.isItTrumpCard && card.cardGroup == leadCardGroup)
                {
                    if (winningCard.cardGroup != leadCardGroup || card.playerCardNumber > winningCard.playerCardNumber)
                    {
                        winningCard = card;
                        winnerIndex = card.ownerIndex;
                    }
                }
            }
        }

        return winnerIndex;
    }



    private IEnumerator EvaluateTrick3()
    {
        yield return new WaitForSeconds(0.6f);

        int winner =
            CardEvaluator.FindTrickWinner(
                currentTrick,
                leadCardGroup,
                GameManager.instance.trumpCardGroup
            );

        yield return new WaitForSeconds(0.6f);

        currentTrick.Clear();

        PlayerTurnSystem.instance.SetTurn(winner);
    }



    public bool IsLegalPlay(CardSwipeController card, int playerIndex)
    {

        if (!isLeadSet)
            return true;


        bool hasLeadSuit =
            GameManager.instance.DoesPlayerHaveLeadSuit(playerIndex, leadCardGroup);

        if (hasLeadSuit && card.cardGroup != leadCardGroup)
            return false;

        return true;
    }


    private IEnumerator EvaluateTrickOll()
    {
        yield return new WaitForSeconds(0.5f);

        CardGroup trumpSuit = GameManager.instance.trumpCardGroup;

        int winner =
            CardEvaluator.FindTrickWinner(
                currentTrick,
                leadCardGroup,
                trumpSuit
            );

        isTrickWinned = true;

        GameManager.instance.OnTrickFinished(winner);

        //StartCoroutine(ResetTrick(winner));
    }


    private IEnumerator ResetTrick3(int winnerIndex)
    {
        yield return new WaitForSeconds(1.2f);

        currentTrick.Clear();
        isLeadSet = false;
        isTrickWinned = false;
        currentPlayerIndex = winnerIndex; // নতুন trick এ winner lead হবে

        PlayerTurnSystem.instance.SetTurn(winnerIndex);
    }


    private IEnumerator ResetTrickOld(int winnerIndex)
    {
        yield return new WaitForSeconds(1.2f);

        currentTrick.Clear();
        isLeadSet = false;
        isTrickWinned = false;

        PlayerTurnSystem.instance.SetTurn(winnerIndex);
    }
}
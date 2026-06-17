using System.Collections.Generic;
using UnityEngine;

// ============================================================
//  CardEvaluator.cs  —  29 Card Game
//
//  TRUMP RULES:
//  - Any trump card beats any non-trump card
//  - If multiple trump cards played, highest trump rank wins
//  - If no trump played, highest lead-suit card wins
//  - Cards of other suits (not lead, not trump) never win
//
//  TRUMP RANK (highest to lowest):
//  J(18) > 9(17) > A(16) > 10(15) > K(14) > Q(13) > 8(12) > 7(11)
//
//  NON-TRUMP RANK (highest to lowest):
//  J(8) > 9(7) > A(6) > 10(5) > K(4) > Q(3) > 8(2) > 7(1)
// ============================================================

public static class CardEvaluator
{
    // ==========================================================
    //  Assign card group and rank from sprite name
    // ==========================================================

    public static void AssignCardGroupAndRank(CardSwipeController card)
    {
        string[] parts = card.GetComponent<SpriteRenderer>().sprite.name.Split(' ');
        if (parts.Length < 2) return;

        string suit = parts[0];
        string rank = parts[1];

        card.cardGroup = suit switch
        {
            "Spade" => CardGroup.Spade,
            "Club" => CardGroup.Club,
            "Heart" => CardGroup.Heart,
            "Diamond" => CardGroup.Diamond,
            _ => CardGroup.Spade
        };

        card.cardRank = rank switch
        {
            "Jack" => CardRank.Jack,
            "Nine" => CardRank.Nine,
            "Ace" => CardRank.Ace,
            "Ten" => CardRank.Ten,
            "King" => CardRank.King,
            "Queen" => CardRank.Queen,
            "Eight" => CardRank.Eight,
            "Seven" => CardRank.Seven,
            _ => CardRank.Seven
        };

        card.cardNameByGroup = suit;
        card.cardColorGroup = (suit == "Heart" || suit == "Diamond")
                               ? CardColorGroup.RedGroup
                               : CardColorGroup.BlackGroup;
    }

    // ==========================================================
    //  Get rank value for a card
    //  Trump cards: 11-18 (always beat non-trump)
    //  Non-trump:   1-8
    // ==========================================================

    public static int GetRankValue29(CardSwipeController card, CardGroup trumpSuit)
    {
        // Determine if this card is trump based on actual suit enum
        bool isTrump = (trumpSuit != CardGroup.None) && (card.cardGroup == trumpSuit);

        // Set flags on the card so other systems know
        card.isItTrumpCardGroup = isTrump;
        card.isItNormalCardGroup = !isTrump;
        card.isItTrumpCard = isTrump;

        if (isTrump)
        {
            // Trump rank: J=18 (highest) down to 7=11
            return card.cardRank switch
            {
                CardRank.Jack => 18,
                CardRank.Nine => 17,
                CardRank.Ace => 16,
                CardRank.Ten => 15,
                CardRank.King => 14,
                CardRank.Queen => 13,
                CardRank.Eight => 12,
                CardRank.Seven => 11,
                _ => 0
            };
        }
        else
        {
            // Non-trump rank: J=8 (highest) down to 7=1
            return card.cardRank switch
            {
                CardRank.Jack => 8,
                CardRank.Nine => 7,
                CardRank.Ace => 6,
                CardRank.Ten => 5,
                CardRank.King => 4,
                CardRank.Queen => 3,
                CardRank.Eight => 2,
                CardRank.Seven => 1,
                _ => 0
            };
        }
    }

    // ==========================================================
    //  Evaluate card value and assign to player score
    // ==========================================================

    public static void EvaluateCardValue(CardSwipeController card, string player, CardGroup trumpSuit)
    {
        // GetRankValue29 sets isItTrumpCardGroup correctly based on trumpSuit enum
        card.playerCardNumber = GetRankValue29(card, trumpSuit);

        Debug.Log($"[Eval] {card.cardRank} of {card.cardGroup} | " +
                  $"Trump={card.isItTrumpCardGroup} | Value={card.playerCardNumber} | {player}");

        switch (player)
        {
            case "Player1": GameManager.instance.player1CardNumber = card.playerCardNumber; break;
            case "Player2": GameManager.instance.player2CardNumber = card.playerCardNumber; break;
            case "Player3": GameManager.instance.player3CardNumber = card.playerCardNumber; break;
            case "Player4": GameManager.instance.player4CardNumber = card.playerCardNumber; break;
        }
    }

    // ==========================================================
    //  Find trick winner
    // ==========================================================

    public static int FindTrickWinner(
        List<CardSwipeController> trick,
        CardGroup leadSuit,
        CardGroup trumpSuit)
    {
        if (trick == null || trick.Count == 0) return 0;

        CardSwipeController best = trick[0];

        for (int i = 1; i < trick.Count; i++)
        {
            if (IsBetter(trick[i], best, leadSuit, trumpSuit))
                best = trick[i];
        }

        Debug.Log($"[Trick] Winner: P{best.ownerIndex + 1} with " +
                  $"{best.cardRank} of {best.cardGroup} " +
                  $"(trump={best.isItTrumpCardGroup})");

        return best.ownerIndex;
    }

    // ==========================================================
    //  Compare two cards — returns true if challenger beats current
    //
    //  Rules:
    //  1. Trump beats non-trump always
    //  2. Higher trump beats lower trump
    //  3. Higher lead-suit beats lower lead-suit (no trump involved)
    //  4. Off-suit non-trump never wins
    // ==========================================================

    private static bool IsBetter(
        CardSwipeController challenger,
        CardSwipeController current,
        CardGroup leadSuit,
        CardGroup trumpSuit)
    {
        bool cIsTrump = trumpSuit != CardGroup.None && challenger.cardGroup == trumpSuit;
        bool bIsTrump = trumpSuit != CardGroup.None && current.cardGroup == trumpSuit;

        // Rule 1: trump beats non-trump
        if (cIsTrump && !bIsTrump) return true;
        if (!cIsTrump && bIsTrump) return false;

        // Rule 2: both trump — higher rank wins
        if (cIsTrump && bIsTrump)
            return GetRankValue29(challenger, trumpSuit) > GetRankValue29(current, trumpSuit);

        // Rule 3: neither is trump — lead suit beats off-suit
        bool cIsLead = challenger.cardGroup == leadSuit;
        bool bIsLead = current.cardGroup == leadSuit;

        if (cIsLead && !bIsLead) return true;
        if (!cIsLead && bIsLead) return false;

        // Rule 4: same suit — higher rank wins
        if (challenger.cardGroup == current.cardGroup)
            return GetRankValue29(challenger, trumpSuit) > GetRankValue29(current, trumpSuit);

        // Different non-trump non-lead suits — neither wins
        return false;
    }

    // Keep for compatibility
    public static int GetRankValue29New(CardSwipeController card, CardGroup trumpSuit)
        => GetRankValue29(card, trumpSuit);
}
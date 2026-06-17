using System.Collections;
using System.Collections.Generic;
using UnityEngine;


//public enum CardRank
//{
//    Ace = 20, King = 19, Queen = 18, Jack = 17, Ten = 16, Nine = 15, Eight = 14, Seven = 13
//}
// ✅ CORRECT 29 Game Card Power Order
public enum CardRank
{
    Seven = 1, Eight = 2, Queen = 3, King = 4, Ten = 5, Ace = 6, Nine = 7, Jack = 8   // Highest
}

// Right Bower: The jack of the trump suit.
//Left Bower: The jack of the other suit of the same color as the trump suit.
public enum TrumpCardRank              
{
    RightBower_Jack = 30, LeftBower_Jack = 28, Ace = 27, King = 26, Queen = 25, Ten = 24, Nine = 23
}

public enum CardGroup
{
    Spade, Club, Heart, Diamond, None
}

//public enum TrumpGroup
//{
//    None,Spade, Club, Heart, Diamond, Joker, Seventh
//}
public enum TrumpGroup
{
    None, Spade, Club, Heart, Diamond
}

public enum CardColorGroup
{
    RedGroup, BlackGroup
}

public enum PlayerOrderNumber
{
    Player_1, Player_2, Player_3, Player_4
}


public class TrickAndWinManager : MonoBehaviour
{
    public CardRank cardRank;
    public TrumpCardRank trumpCardRank;
   

   


    public void CalculateMaxCardNumberFunc()
    {
        //maxCardNumber = Mathf.Max(player1CardNumber,player2CardNumber,player3CardNumber, player4CardNumber);
    }


}

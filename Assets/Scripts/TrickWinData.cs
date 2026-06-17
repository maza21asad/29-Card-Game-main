//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;

//public enum GameDifficulty { Easy, Medium, Hard }

//[CreateAssetMenu(fileName = "Scriptable", menuName = "Scriptable/TrickWinData")]
//public class TrickWinData : ScriptableObject
//{
//    public GameDifficulty difficulty = GameDifficulty.Medium;

//    public int player1TrickCount;
//    public int player2TrickCount;
//    public int player3TrickCount;
//    public int player4TrickCount;

//    public int teamAScore; 
//    public int teamBScore;

//    public int dealerPlayerIndex;

//    public void ResetForNewRound()
//    {
//        player1TrickCount = 0;
//        player2TrickCount = 0;
//        player3TrickCount = 0;
//        player4TrickCount = 0;
//    }

//    public void ResetForNewGame()
//    {
//        player1TrickCount = 0;
//        player2TrickCount = 0;
//        player3TrickCount = 0;
//        player4TrickCount = 0;
//        teamAScore = 0;
//        teamBScore = 0;
//    }
//}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum GameDifficulty { Easy, Medium, Hard }

[CreateAssetMenu(fileName = "Scriptable", menuName = "Scriptable/TrickWinData")]
public class TrickWinData : ScriptableObject
{
    public GameDifficulty difficulty = GameDifficulty.Medium;

    public int player1TrickCount;
    public int player2TrickCount;
    public int player3TrickCount;
    public int player4TrickCount;

    public int teamAScore;
    public int teamBScore;

    // dealerPlayerIndex is saved/loaded via PlayerPrefs so it survives scene reloads
    public int dealerPlayerIndex
    {
        get => PlayerPrefs.GetInt("DealerPlayerIndex", 0);
        set { PlayerPrefs.SetInt("DealerPlayerIndex", value); PlayerPrefs.Save(); }
    }

    public void ResetForNewRound()
    {
        player1TrickCount = 0;
        player2TrickCount = 0;
        player3TrickCount = 0;
        player4TrickCount = 0;
    }

    public void ResetForNewGame()
    {
        player1TrickCount = 0;
        player2TrickCount = 0;
        player3TrickCount = 0;
        player4TrickCount = 0;
        teamAScore = 0;
        teamBScore = 0;
        // Reset dealer to 0 when starting a brand new game
        PlayerPrefs.SetInt("DealerPlayerIndex", 0);
        PlayerPrefs.Save();
    }
}

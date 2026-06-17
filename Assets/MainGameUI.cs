using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class MainGameUI : MonoBehaviour
{
    [Header("Player Name Texts")]
    [SerializeField] private TextMeshProUGUI mainPlayerNameText;
    [SerializeField] private TextMeshProUGUI multiplayer1NameText;
    [SerializeField] private TextMeshProUGUI multiplayer2NameText;
    [SerializeField] private TextMeshProUGUI multiplayer3NameText;

    [Header("Player Coin Texts")]
    [SerializeField] private TextMeshProUGUI mainPlayerCoinText;
    [SerializeField] private TextMeshProUGUI multiplayer1CoinText;
    [SerializeField] private TextMeshProUGUI multiplayer2CoinText;
    [SerializeField] private TextMeshProUGUI multiplayer3CoinText;

    /// <summary>
    /// Sets player names in the UI. Can be called from any multiplayer script.
    /// </summary>
    /// <param name="mainPlayer">Local player's name</param>
    /// <param name="player1">Multiplayer 1 name</param>
    /// <param name="player2">Multiplayer 2 name</param>
    /// <param name="player3">Multiplayer 3 name</param>
    /// 

    [Header("Suit Display System")]
    [SerializeField] private Image suitImageDisplay;
    [SerializeField] private TextMeshProUGUI suitTextDisplay;
    [SerializeField] private Sprite[] spadeSprites;
    [SerializeField] private Sprite[] clubSprites;
    [SerializeField] private Sprite[] heartSprites;
    [SerializeField] private Sprite[] diamondSprites;

    public enum SuitType { Spade, Club, Heart, Diamond }

    

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    /// <summary>
    /// Sets player names in the UI.
    /// </summary>
    public void SetPlayerNames(string mainPlayer, string player1, string player2, string player3)
    {
        if (mainPlayerNameText != null) mainPlayerNameText.text = mainPlayer;
        if (multiplayer1NameText != null) multiplayer1NameText.text = player1;
        if (multiplayer2NameText != null) multiplayer2NameText.text = player2;
        if (multiplayer3NameText != null) multiplayer3NameText.text = player3;
    }

    /// <summary>
    /// Set local/main player coin text
    /// </summary>
    public void SetMainPlayerCoins(int coins)
    {
        if (mainPlayerCoinText != null) mainPlayerCoinText.text = coins.ToString();
    }

    /// <summary>
    /// Set multiplayer 1 coin text
    /// </summary>
    public void SetMultiplayer1Coins(int coins)
    {
        if (multiplayer1CoinText != null) multiplayer1CoinText.text = coins.ToString();
    }

    /// <summary>
    /// Set multiplayer 2 coin text
    /// </summary>
    public void SetMultiplayer2Coins(int coins)
    {
        if (multiplayer2CoinText != null) multiplayer2CoinText.text = coins.ToString();
    }

    /// <summary>
    /// Set multiplayer 3 coin text
    /// </summary>
    public void SetMultiplayer3Coins(int coins)
    {
        if (multiplayer3CoinText != null) multiplayer3CoinText.text = coins.ToString();
    }


    public void ShowRandomSuit(SuitType suit)
    {
        Sprite selectedSprite = null;
        string suitName = "";

        switch (suit)
        {
            case SuitType.Spade:
                selectedSprite = spadeSprites[Random.Range(0, spadeSprites.Length)];
                suitName = "Spade";
                break;
            case SuitType.Club:
                selectedSprite = clubSprites[Random.Range(0, clubSprites.Length)];
                suitName = "Club";
                break;
            case SuitType.Heart:
                selectedSprite = heartSprites[Random.Range(0, heartSprites.Length)];
                suitName = "Heart";
                break;
            case SuitType.Diamond:
                selectedSprite = diamondSprites[Random.Range(0, diamondSprites.Length)];
                suitName = "Diamond";
                break;
        }

        if (suitImageDisplay != null) suitImageDisplay.sprite = selectedSprite;
        if (suitTextDisplay != null) suitTextDisplay.text = $"This candidate suit is {suitName}.";
    }


    public void ShowRandomSuitAutomatically()
    {
        int randomIndex = Random.Range(0, 4); // 0 to 3
        SuitType randomSuit = (SuitType)randomIndex;
        ShowRandomSuit(randomSuit);
    }
}

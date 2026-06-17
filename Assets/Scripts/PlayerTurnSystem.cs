//using System;
//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using UnityEngine.UI;

//public enum WhoosePlayerTurn
//{
//    Player1, Player2, Player3, Player4
//}

//public class PlayerTurnSystem : MonoBehaviour
//{
//    public static PlayerTurnSystem instance;
//    public static event Action<WhoosePlayerTurn> OnWhoosePlayerTurn;
//    public int turnCount;
//    public string firstPlayerTurn, secondPlayerTurn, thirdPlayerTurn, fourthPlayerTurn;
//    public bool is1stPlayerTurn, is2ndPlayerTurn, is3rdPlayerTurn, is4thPlayerTurn;
//    public bool isFirstPlayerDealer, isSecondAiplayerAreDealer, isthirdAiplayerAreDealer, isFourthAiplayerAreDealer;
//    public bool isDealerPlayerServedTheCard;
//    public TurnData turnData;
//    public Cards card;

//    public Image trupmShowerUI;
//    public SpriteRenderer leadCardSprite;
//    public Text leadCardText;
//    public int nextPlayerIndex;
//    public GameObject turnIndicatorP1, turnIndicatorP2, turnIndicatorP3, turnIndicatorP4;

//    public int currentPlayerIndex;
//    public GameObject[] turnIndicators; 

//    private bool waitingForPlay = false;
//    public bool isTurnLocked;



//    private void Awake()
//    {
//        if (instance == null)
//        {
//            instance = this;
//        }
//    }


//    private void OnEnable()
//    {
//        GameManager.OnFinalTrumpSelected += PlayTurnAfterTrumpSelected;
//    }

//    private void OnDisable()
//    {
//        GameManager.OnFinalTrumpSelected -= PlayTurnAfterTrumpSelected;
//    }

//    private void Start()
//    {

//    }


//    public void PlayTurnAfterTrumpSelected()
//    {
//        int playerIndexToPlay = GameManager.instance.leadCard_Serving_PlayerIndex % 4; 
//        SetTurn(playerIndexToPlay);
//    }


//    public void SetTurn(int playerIndex)
//    {
//        currentPlayerIndex = playerIndex;
//        waitingForPlay = false;

//        UpdateTurnIndicators(playerIndex);

//        if (GameManager.instance.IsHuman(playerIndex))
//        {
//            PlayerController1.instance.canPlay = true;
//            Debug.Log("Human turn active: " + playerIndex);
//        }
//        else
//        {
//            PlayerController1.instance.canPlay = false;
//            StartCoroutine(AIPlay(playerIndex));
//        }
//    }

//    private IEnumerator AIPlay(int playerIndex)
//    {
//        if (waitingForPlay) yield break;
//        waitingForPlay = true;

//        yield return new WaitForSeconds(0.7f); 

//        GameObject aiObj = GameManager.instance.GetAIByPlayerIndex(playerIndex);
//        if (aiObj == null) yield break;

//        switch (playerIndex)
//        {
//            //case 1:
//            //    aiObj.GetComponent<AiPlayerTwoController>().CardServingFunc(playerIndex);
//            //    break;
//            //case 2:
//            //    aiObj.GetComponent<AiPlayerThreeController>().CardServingFunc(playerIndex);
//            //    break;
//            //case 3:
//            //    aiObj.GetComponent<AiPlayerController>().CardServingFunc(playerIndex);
//            //    break;

//            case 1:
//                aiObj.GetComponent<AIPlayer>().CardServingFunc(playerIndex);
//                break;
//            case 2:
//                aiObj.GetComponent<AIPlayer>().CardServingFunc(playerIndex);
//                break;
//            case 3:
//                aiObj.GetComponent<AIPlayer>().CardServingFunc(playerIndex);
//                break;
//        }

//        Debug.Log("AI played: " + playerIndex);
//    }


//    public void OnPlayerFinishedTurn5()
//    {
//        isTurnLocked = false;

//        int next = (currentPlayerIndex + 1) % 4;
//        SetTurn(next);

//        Debug.Log("Next : " + next);
//    }



//    public void ResetAllTurnFlags()
//    {
//        is1stPlayerTurn = is2ndPlayerTurn = is3rdPlayerTurn = is4thPlayerTurn = false;
//        isFirstPlayerDealer = isSecondAiplayerAreDealer = isthirdAiplayerAreDealer = isFourthAiplayerAreDealer = false;
//    }

//    public void OnPlayerFinishedTurn()
//    {
//        if (TrickManager.instance.currentTrick.Count >= 4)
//            return; // trick শেষ হলে এখানে কিছু করবে না

//        int next = (currentPlayerIndex + 1) % 4;
//        SetTurn(next);

//        Debug.Log("Next mid-trick : " + next);
//    }


//    public void OnPlayerFinishedTurn3()
//    {
//        waitingForPlay = false;

//        if (TrickManager.instance.currentTrick.Count >= 4)
//            return;

//        int next = (currentPlayerIndex + 1) % 4;
//        SetTurn(next);
//    }

//    private void UpdateTurnIndicators(int index)
//    {

//    }


//    public void SetTurn2(int index)
//    {
//        currentPlayerIndex = index;
//        waitingForPlay = false;

//        for (int i = 0; i < turnIndicators.Length; i++)
//            turnIndicators[i].SetActive(i == index);


//        //OnTurnStarted(index);
//    }


//    private void OnTurnStarted(int index)
//    {
//        if (GameManager.instance.IsHuman(index))
//        {

//        }
//        else
//        {
//            StartCoroutine(AIPlay(index));
//        }
//    }


//    private IEnumerator AIPlay2(int index)
//    {
//        waitingForPlay = true;
//        yield return new WaitForSeconds(0.8f);

//        int aiIndex = index - 1; 

//        if (aiIndex < 0 || aiIndex >= GameManager.instance.aiPlayers.Count)
//            yield break;

//        GameObject aiObj = GameManager.instance.aiPlayers[aiIndex];

//        if (aiIndex == 0)
//        {
//            var ai = aiObj.GetComponent<AiPlayerTwoController>();
//            ai.CardServingFunc(index); 
//        }
//        else if (aiIndex == 1)
//        {
//            var ai = aiObj.GetComponent<AiPlayerThreeController>();
//            ai.CardServingFunc(index);
//        }
//        else if (aiIndex == 2)
//        {
//            var ai = aiObj.GetComponent<AiPlayerController>();
//            ai.CardServingFunc(index);
//        }
//    }




//    public void OnPlayerFinishedTurn2()
//    {
//        waitingForPlay = false;

//        if (TrickManager.instance.currentTrick.Count >= 4)
//            return;  


//        int next = (currentPlayerIndex + 1) % 4;
//        SetTurn(next);
//    }



//    public void SetTurnOld(int playerIndex)
//    {
//        is1stPlayerTurn = is2ndPlayerTurn = is3rdPlayerTurn = is4thPlayerTurn = false;
//        isFirstPlayerDealer = isSecondAiplayerAreDealer = isthirdAiplayerAreDealer = isFourthAiplayerAreDealer = false;

//        if (playerIndex == 0)
//        {
//            is1stPlayerTurn = true;
//            turnIndicatorP1.SetActive(true);
//        }

//        else if (playerIndex == 1)
//        {
//            is2ndPlayerTurn = true;
//            //turnIndicatorP1.SetActive(false);
//            turnIndicatorP2.SetActive(true);
//            //turnIndicatorP3.SetActive(false);
//            //turnIndicatorP4.SetActive(false);
//        }

//        else if (playerIndex == 2)
//        {
//            is3rdPlayerTurn = true;
//            //turnIndicatorP1.SetActive(false);
//            //turnIndicatorP2.SetActive(false);
//            turnIndicatorP3.SetActive(true);
//            //turnIndicatorP4.SetActive(false);
//        }

//        else if (playerIndex == 3)
//        {
//            is4thPlayerTurn = true;

//            turnIndicatorP4.SetActive(true);
//        }


//        if (playerIndex == 0) isFirstPlayerDealer = true;
//        else if (playerIndex == 1) isSecondAiplayerAreDealer = true;
//        else if (playerIndex == 2) isthirdAiplayerAreDealer = true;
//        else if (playerIndex == 3) isFourthAiplayerAreDealer = true;

//        OnWhoosePlayerTurn?.Invoke((WhoosePlayerTurn)playerIndex);
//    }


//    public void NextTurnFunc()
//    {
//        currentPlayerIndex = is1stPlayerTurn ? 0 :
//                             is2ndPlayerTurn ? 1 :
//                             is3rdPlayerTurn ? 2 : 3;

//        nextPlayerIndex = (currentPlayerIndex + 1) % 4;

//        SetTurn(nextPlayerIndex); 
//    }


//    public void WhooseTurnAfterTrickWin()
//    {
//        if (GameManager.instance.isPlayer1WinTheTrick) SetTurn(0);
//        else if (GameManager.instance.isPlayer2WinTheTrick) SetTurn(1);
//        else if (GameManager.instance.isPlayer3WinTheTrick) SetTurn(2);
//        else if (GameManager.instance.isPlayer4WinTheTrick) SetTurn(3);
//    }

//    public void TrumpShower()
//    {
//        StartCoroutine(TrumpSeq());
//    }

//    private IEnumerator TrumpSeq()
//    {
//        yield return new WaitForSeconds(0.1f);
//    }



//}


using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum WhoosePlayerTurn
{
    Player1, Player2, Player3, Player4
}

public class PlayerTurnSystem : MonoBehaviour
{
    public static PlayerTurnSystem instance;
    public static event Action<WhoosePlayerTurn> OnWhoosePlayerTurn;
    public int turnCount;
    public string firstPlayerTurn, secondPlayerTurn, thirdPlayerTurn, fourthPlayerTurn;
    public bool is1stPlayerTurn, is2ndPlayerTurn, is3rdPlayerTurn, is4thPlayerTurn;
    public bool isFirstPlayerDealer, isSecondAiplayerAreDealer, isthirdAiplayerAreDealer, isFourthAiplayerAreDealer;
    public bool isDealerPlayerServedTheCard;
    public TurnData turnData;
    public Cards card;

    public Image trupmShowerUI;
    public SpriteRenderer leadCardSprite;
    public Text leadCardText;
    public int nextPlayerIndex;
    public GameObject turnIndicatorP1, turnIndicatorP2, turnIndicatorP3, turnIndicatorP4;

    public int currentPlayerIndex;
    public GameObject[] turnIndicators;

    private bool waitingForPlay = false;
    public bool isTurnLocked;



    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }


    private void OnEnable()
    {
        GameManager.OnFinalTrumpSelected += PlayTurnAfterTrumpSelected;
    }

    private void OnDisable()
    {
        GameManager.OnFinalTrumpSelected -= PlayTurnAfterTrumpSelected;
    }

    private void Start()
    {

    }


    public void PlayTurnAfterTrumpSelected()
    {
        int playerIndexToPlay = GameManager.instance.leadCard_Serving_PlayerIndex % 4;
        SetTurn(playerIndexToPlay);
    }


    public void SetTurn(int playerIndex)
    {
        currentPlayerIndex = playerIndex;
        waitingForPlay = false;

        UpdateTurnIndicators(playerIndex);

        if (GameManager.instance.IsHuman(playerIndex))
        {
            PlayerController1.instance.canPlay = true;
            Debug.Log("Human turn active: " + playerIndex);
        }
        else
        {
            PlayerController1.instance.canPlay = false;
            StartCoroutine(AIPlay(playerIndex));
        }
    }

    private IEnumerator AIPlay(int playerIndex)
    {
        if (waitingForPlay) yield break;
        waitingForPlay = true;

        yield return new WaitForSeconds(0.7f);

        GameObject aiObj = GameManager.instance.GetAIByPlayerIndex(playerIndex);
        if (aiObj == null) yield break;

        AIPlayer ai = aiObj.GetComponent<AIPlayer>();
        if (ai != null)
            ai.CardServingFunc(playerIndex);

        Debug.Log("AI played: P" + (playerIndex + 1));
    }


    public void OnPlayerFinishedTurn5()
    {
        isTurnLocked = false;

        int next = (currentPlayerIndex + 1) % 4;
        SetTurn(next);

        Debug.Log("Next : " + next);
    }



    public void ResetAllTurnFlags()
    {
        is1stPlayerTurn = is2ndPlayerTurn = is3rdPlayerTurn = is4thPlayerTurn = false;
        isFirstPlayerDealer = isSecondAiplayerAreDealer = isthirdAiplayerAreDealer = isFourthAiplayerAreDealer = false;
    }

    public void OnPlayerFinishedTurn()
    {
        if (TrickManager.instance.currentTrick.Count >= 4)
            return; // trick শেষ হলে এখানে কিছু করবে না

        int next = (currentPlayerIndex + 1) % 4;
        SetTurn(next);

        Debug.Log("Next mid-trick : " + next);
    }


    public void OnPlayerFinishedTurn3()
    {
        waitingForPlay = false;

        if (TrickManager.instance.currentTrick.Count >= 4)
            return;

        int next = (currentPlayerIndex + 1) % 4;
        SetTurn(next);
    }

    private void UpdateTurnIndicators(int index)
    {

    }


    public void SetTurn2(int index)
    {
        currentPlayerIndex = index;
        waitingForPlay = false;

        for (int i = 0; i < turnIndicators.Length; i++)
            turnIndicators[i].SetActive(i == index);


        //OnTurnStarted(index);
    }


    private void OnTurnStarted(int index)
    {
        if (GameManager.instance.IsHuman(index))
        {

        }
        else
        {
            StartCoroutine(AIPlay(index));
        }
    }


    private IEnumerator AIPlay2(int index)
    {
        waitingForPlay = true;
        yield return new WaitForSeconds(0.8f);

        int aiIndex = index - 1;

        if (aiIndex < 0 || aiIndex >= GameManager.instance.aiPlayers.Count)
            yield break;

        GameObject aiObj = GameManager.instance.aiPlayers[aiIndex];
        AIPlayer ai = aiObj.GetComponent<AIPlayer>();
        if (ai != null)
            ai.CardServingFunc(index);
    }




    public void OnPlayerFinishedTurn2()
    {
        waitingForPlay = false;

        if (TrickManager.instance.currentTrick.Count >= 4)
            return;


        int next = (currentPlayerIndex + 1) % 4;
        SetTurn(next);
    }



    public void SetTurnOld(int playerIndex)
    {
        is1stPlayerTurn = is2ndPlayerTurn = is3rdPlayerTurn = is4thPlayerTurn = false;
        isFirstPlayerDealer = isSecondAiplayerAreDealer = isthirdAiplayerAreDealer = isFourthAiplayerAreDealer = false;

        if (playerIndex == 0)
        {
            is1stPlayerTurn = true;
            turnIndicatorP1.SetActive(true);
        }

        else if (playerIndex == 1)
        {
            is2ndPlayerTurn = true;
            //turnIndicatorP1.SetActive(false);
            turnIndicatorP2.SetActive(true);
            //turnIndicatorP3.SetActive(false);
            //turnIndicatorP4.SetActive(false);
        }

        else if (playerIndex == 2)
        {
            is3rdPlayerTurn = true;
            //turnIndicatorP1.SetActive(false);
            //turnIndicatorP2.SetActive(false);
            turnIndicatorP3.SetActive(true);
            //turnIndicatorP4.SetActive(false);
        }

        else if (playerIndex == 3)
        {
            is4thPlayerTurn = true;

            turnIndicatorP4.SetActive(true);
        }


        if (playerIndex == 0) isFirstPlayerDealer = true;
        else if (playerIndex == 1) isSecondAiplayerAreDealer = true;
        else if (playerIndex == 2) isthirdAiplayerAreDealer = true;
        else if (playerIndex == 3) isFourthAiplayerAreDealer = true;

        OnWhoosePlayerTurn?.Invoke((WhoosePlayerTurn)playerIndex);
    }


    public void NextTurnFunc()
    {
        currentPlayerIndex = is1stPlayerTurn ? 0 :
                             is2ndPlayerTurn ? 1 :
                             is3rdPlayerTurn ? 2 : 3;

        nextPlayerIndex = (currentPlayerIndex + 1) % 4;

        SetTurn(nextPlayerIndex);
    }


    public void WhooseTurnAfterTrickWin()
    {
        if (GameManager.instance.isPlayer1WinTheTrick) SetTurn(0);
        else if (GameManager.instance.isPlayer2WinTheTrick) SetTurn(1);
        else if (GameManager.instance.isPlayer3WinTheTrick) SetTurn(2);
        else if (GameManager.instance.isPlayer4WinTheTrick) SetTurn(3);
    }

    public void TrumpShower()
    {
        StartCoroutine(TrumpSeq());
    }

    private IEnumerator TrumpSeq()
    {
        yield return new WaitForSeconds(0.1f);
    }



}
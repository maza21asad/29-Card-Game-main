using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;
using DG.Tweening;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Linq;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public static event Action OnFinalTrumpSelected, OnAllCardServed, OnSelectedTrump;
    public Cards card;

    public TrumpRevealPopup trumpRevealPopup;

    public TrickWinData trickWinData;
    public float cardScale = 0.2f;
    public float waitTimeAmount = 0.1f;
    public List<SpriteRenderer> player01PlaceHolder;
    public List<SpriteRenderer> player02PlaceHolder;
    public List<SpriteRenderer> player03PlaceHolder;
    public List<SpriteRenderer> player04PlaceHolder;

    public int player1CardNumber, player2CardNumber, player3CardNumber, player4CardNumber;
    public int maxCardNumber;

    public PlayerController1 playerController1;
    public AIPlayer playerController2;
    public AIPlayer playerController3;
    public AIPlayer playerController4;

    public List<GameObject> dealerPlayerSelectedIconIMAGE;
    public List<GameObject> playerWiseDealerPosition;
    public int leadCard_Serving_PlayerIndex;
    public List<Sprite> servingCards;
    public Transform[] boardMidPoints;
    public Sprite firstTrumpCards;
    public SpriteRenderer firstTrumpCardsRenderer, selectedFirstTrumpSprite;
    public Image firstTrumpCardsImage;
    public GameObject firstTrumpPanel, secondTrumpPanel;
    public List<GameObject> servingPlayer01PlaceHolder;
    public List<GameObject> servingPlayer02PlaceHolder;
    public List<GameObject> servingPlayer03PlaceHolder;
    public List<GameObject> servingPlayer04PlaceHolder;
    public Text firstTrumpDeciding, firstTrumpText;
    public TextMeshProUGUI fourthPlayerPassedText, playerPassedText, secondPlayerPassedText, thirdPlayerPassedText;
    public bool isClubChosenForTrump, isSpadeChosenForTrump, isHeartChosenForTrump, isDiamondChosenForTrump;
    public GameObject clubChosenIcon, spadeChosenIcon, heartChosenIcon, diamondChosenIcon;
    public Text secondTrumpSelectedText, spadeSelectedText, heartSelectedText, diamondSelectedText, makeSecondTrumpText;
    public Sprite selectedTrumpImage;
    public Sprite[] trumpIconSprites;
    public GameObject firstPlayerClub, secondPlayerClub, thirdPlayerClub, fourthPlayerClub;
    public GameObject firstPlayerSpade, secondPlayerSpade, thirdPlayerSpade, fourthPlayerSpade;
    public GameObject firstPlayerHeart, secondPlayerHeart, thirdPlayerHeart, fourthPlayerHeart;
    public GameObject firstPlayerDiamond, secondPlayerDiamond, thirdPlayerDiamond, fourthPlayerDiamond;
    public bool isFinalTrumpSelescted;
    public bool isPlayer1WinTheTrick, isPlayer2WinTheTrick, isPlayer3WinTheTrick, isPlayer4WinTheTrick, isTrickWinCompleted, isGameWinChecked;

    public GameObject gameWinPanel;
    public GameObject selectedAndServedFourthPlayer, selectedAndServedThirdPlayer, selectedAndServedSecondPlayer, selectedAndServedFisrtPlayer;
    public Transform firstPlayerUiPosition, secondPlayerUiPosition, thirdPlayerUiPosition, fourthPlayerUiPosition, trickWinnerPosition;

    public int player1Score, player2Score, player3Score, player4Score;
    public TextMeshProUGUI player1ScoreText, player2ScoreText, player3ScoreText, player4ScoreText;
    public Text player1ScoreTextAtWinPanel, player2ScoreTextAtWinPanel, player3ScoreTextAtWinPanel, player4ScoreTextAtWinPanel;
    public Text player1WinTextAtWinPanel, player2WinTextAtWinPanel, player3WinTextAtWinPanel, player4WinTextAtWinPanel;
    public bool isAllCardServed;

    public string cardName;

    public int cardNumb, winnerIndex;
    public GameObject trickWinPanel;
    public Text trickWinText;
    public CardGroup currentLeadGroup;

    public Text teamA_Score, teamB_Score;

    public GameObject[] finalGameWinPanel;
    public List<Text> finalRound_Team_WinText;
    public bool isCardGroupAssigned;
    public static event Action OnCardGroupAssign, OnTrickWin;

    public GameObject[] winVfx;
    public Transform[] playerWinPoint;
    public GameObject trickWinVfx, roundWinVfx;

    public GameObject[] playerBackCards;
    public GameObject clubOnSecondPanel;

    public GameObject biddingPanel;

    public Text trumpText29;
    public CardGroup trumpCardGroup = CardGroup.None;

    public GameObject nextDealButton;

    public GameObject diamondSelectedTickSign, heartSelectedTickSign, clubSelectedTickSign, spadeSelectedTickSign, seventhSelectedTickSign, jokerSelectedTickSign;
    public GameObject diamondSelectedCardSprite, heartSelectedCardSprite, clubSelectedCardSprite, spadeSelectedCardSprite, seventhSelectedCardSprite, jokerSelectedCardSprite;
    public GameObject playSingleHandPanel;

    public int ourPointValue, theirPointValue;
    public Text ourPointText, theirPointText;
    public GameObject trumpBackSprite;

    public int winScore;

    public Text topBidderText, topBidShownTextInGameWinPanel, ourPointShownText, theirPointShownText;

    public WinAndDefeatCounter winAndDefeatCounter;

    public bool isAllFourCardsSameAsLeadCard;
    public List<GameObject> players;
    public List<GameObject> aiPlayers;
    public bool isItTrumpCardEvaluator;

    



    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            //DontDestroyOnLoad(gameObject);
        }

        for (int i = 0; i < 5; i++)
        {
            playerController1.cardsOnHand[i].transform.position = playerWiseDealerPosition[trickWinData.dealerPlayerIndex].transform.position;
            playerController2.cardsOnHand[i].transform.position = playerWiseDealerPosition[trickWinData.dealerPlayerIndex].transform.position;
            playerController3.cardsOnHand[i].transform.position = playerWiseDealerPosition[trickWinData.dealerPlayerIndex].transform.position;
            playerController4.cardsOnHand[i].transform.position = playerWiseDealerPosition[trickWinData.dealerPlayerIndex].transform.position;

        }
    }

    private void Start()
    {
        StartCoroutine(DelayCardGroupAssignSeq());
        trickWinData.ResetForNewRound();

        if (trickWinData.teamAScore > 10 || trickWinData.teamBScore > 10)
        {
            trickWinData.ResetForNewGame();
        }

        trickWinVfx.GetComponent<ParticleSystem>().Stop();

        roundWinVfx.GetComponent<ParticleSystem>().Stop();


        winAndDefeatCounter.enabled = true;
    }

    private IEnumerator DelayCardGroupAssignSeq()
    {
        CardServeAndDealerSelevtorFunc();
        yield return new WaitForSeconds(8);
        isCardGroupAssigned = true;
        OnCardGroupAssign?.Invoke();

    }

    public void OnClickAnotherRoundButton()
    {
        CardServeAndDealerSelevtorFunc();

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }


    public void CardServeAndDealerSelevtorFunc()
    {
        List<Sprite> tempDeck = new List<Sprite>(card.allCardSprite);

        for (int s = 0; s < tempDeck.Count; s++)
        {
            Sprite temp = tempDeck[s];
            int randomIndex = Random.Range(s, tempDeck.Count);
            tempDeck[s] = tempDeck[randomIndex];
            tempDeck[randomIndex] = temp;
        }

        servingCards = tempDeck.GetRange(0, 32);


        Invoke("FirstCardServingFunc", 0.3f);

        DealerPlayerSelection();
    }


    public void DealerPlayerSelection()
    {

        dealerPlayerSelectedIconIMAGE[trickWinData.dealerPlayerIndex].SetActive(true);
        leadCard_Serving_PlayerIndex = trickWinData.dealerPlayerIndex + 1;

        for (int i = 0; i < playerWiseDealerPosition.Count; i++)
        {
            playerController1.cardsOnHand[i].transform.position = playerWiseDealerPosition[trickWinData.dealerPlayerIndex].transform.position;
            playerController2.cardsOnHand[i].transform.position = playerWiseDealerPosition[trickWinData.dealerPlayerIndex].transform.position;
            playerController3.cardsOnHand[i].transform.position = playerWiseDealerPosition[trickWinData.dealerPlayerIndex].transform.position;
            playerController4.cardsOnHand[i].transform.position = playerWiseDealerPosition[trickWinData.dealerPlayerIndex].transform.position;
        }
    }



    public void FirstCardServingFunc()
    {
        player01PlaceHolder[0].sprite = servingCards[0];
        player02PlaceHolder[0].sprite = servingCards[1];
        player03PlaceHolder[0].sprite = servingCards[2];
        player04PlaceHolder[0].sprite = servingCards[3];

        SoundManager.instance.audioSource.PlayOneShot(SoundManager.instance.cardServingClip, 1);

        player02PlaceHolder[0].transform.DOScale(Vector3.one * cardScale, 0.1f).SetEase(Ease.Linear);
        player02PlaceHolder[0].transform.DOMove(servingPlayer02PlaceHolder[0].transform.position, 0.5f).SetEase(Ease.InOutSine).OnComplete(() =>
        {
            playerBackCards[0].SetActive(true);
            //player02PlaceHolder[0].transform.DOScale(Vector3.zero * cardScale, 0.1f).SetEase(Ease.Linear);
            player01PlaceHolder[0].transform.DOScale(Vector3.one * cardScale, 0.1f).SetEase(Ease.Linear);
            player01PlaceHolder[0].transform.DOMove(servingPlayer01PlaceHolder[0].transform.position, 0.5f).SetEase(Ease.OutQuad).OnComplete(() =>
            {
                player04PlaceHolder[0].transform.DOScale(Vector3.one * cardScale, 0.1f).SetEase(Ease.Linear);
                player04PlaceHolder[0].transform.DOMove(servingPlayer04PlaceHolder[0].transform.position, 0.5f).SetEase(Ease.InSine).OnComplete(() =>
                {
                    playerBackCards[2].SetActive(true);
                    player03PlaceHolder[0].transform.DOScale(Vector3.one * cardScale, 0.1f).SetEase(Ease.Linear);
                    player03PlaceHolder[0].transform.DOMove(servingPlayer03PlaceHolder[0].transform.position, 0.5f).SetEase(Ease.OutSine).OnComplete(() =>
                    {
                        playerBackCards[1].SetActive(true);
                    });
                    FirstAndSecondSeq();
                });
            });
        });
    }

    public void FirstAndSecondSeq()
    {
        StartCoroutine(SeqOne());
    }

    private IEnumerator SeqOne()
    {
        yield return new WaitForSeconds(waitTimeAmount);
        SecondCardServingFunc();
    }


    public void SecondCardServingFunc()
    {
        player01PlaceHolder[1].sprite = servingCards[4];
        player02PlaceHolder[1].sprite = servingCards[5];
        player03PlaceHolder[1].sprite = servingCards[6];
        player04PlaceHolder[1].sprite = servingCards[7];


        player02PlaceHolder[1].transform.DOScale(Vector3.one * cardScale, 0.1f).SetEase(Ease.Linear);
        player02PlaceHolder[1].transform.DOMove(servingPlayer02PlaceHolder[1].transform.position, 0.5f).SetEase(Ease.InOutSine).OnComplete(() =>
        {
            player01PlaceHolder[1].transform.DOScale(Vector3.one * cardScale, 0.1f).SetEase(Ease.Linear);
            player01PlaceHolder[1].transform.DOMove(servingPlayer01PlaceHolder[1].transform.position, 0.5f).SetEase(Ease.OutQuad).OnComplete(() =>
            {
                player04PlaceHolder[1].transform.DOScale(Vector3.one * cardScale, 0.1f).SetEase(Ease.Linear);
                player04PlaceHolder[1].transform.DOMove(servingPlayer04PlaceHolder[1].transform.position, 0.5f).SetEase(Ease.InSine).OnComplete(() =>
                {
                    player03PlaceHolder[1].transform.DOScale(Vector3.one * cardScale, 0.1f).SetEase(Ease.Linear);
                    player03PlaceHolder[1].transform.DOMove(servingPlayer03PlaceHolder[1].transform.position, 0.5f).SetEase(Ease.OutSine);
                    SecondAndThirdSeq();
                });
            });
        });
    }


    public void SecondAndThirdSeq()
    {
        StartCoroutine(SeqTwo());
    }

    private IEnumerator SeqTwo()
    {
        yield return new WaitForSeconds(waitTimeAmount);
        ThirdCardServingFunc();
    }


    public void ThirdCardServingFunc()
    {
        player01PlaceHolder[2].sprite = servingCards[8];
        player02PlaceHolder[2].sprite = servingCards[9];
        player03PlaceHolder[2].sprite = servingCards[10];
        player04PlaceHolder[2].sprite = servingCards[11];
        SoundManager.instance.audioSource.PlayOneShot(SoundManager.instance.cardServingClip, 1);

        player02PlaceHolder[2].transform.DOScale(Vector3.one * cardScale, 0.1f).SetEase(Ease.Linear);
        player02PlaceHolder[2].transform.DOMove(servingPlayer02PlaceHolder[2].transform.position, 0.5f).SetEase(Ease.InOutSine).OnComplete(() =>
        {
            player01PlaceHolder[2].transform.DOScale(Vector3.one * cardScale, 0.1f).SetEase(Ease.Linear);
            player01PlaceHolder[2].transform.DOMove(servingPlayer01PlaceHolder[2].transform.position, 0.5f).SetEase(Ease.OutQuad).OnComplete(() =>
            {
                player04PlaceHolder[2].transform.DOScale(Vector3.one * cardScale, 0.1f).SetEase(Ease.Linear);
                player04PlaceHolder[2].transform.DOMove(servingPlayer04PlaceHolder[2].transform.position, 0.5f).SetEase(Ease.InSine).OnComplete(() =>
                {
                    player03PlaceHolder[2].transform.DOScale(Vector3.one * cardScale, 0.1f).SetEase(Ease.Linear);
                    player03PlaceHolder[2].transform.DOMove(servingPlayer03PlaceHolder[2].transform.position, 0.5f).SetEase(Ease.OutSine);
                    ThirdAndFourthSeq();
                });
            });
        });
    }

    public void ThirdAndFourthSeq()
    {
        StartCoroutine(SeqThree());
    }

    private IEnumerator SeqThree()
    {
        yield return new WaitForSeconds(waitTimeAmount);
        FourthCardServingFunc();
    }

    public void FourthCardServingFunc()
    {
        player01PlaceHolder[3].sprite = servingCards[12];
        player02PlaceHolder[3].sprite = servingCards[13];
        player03PlaceHolder[3].sprite = servingCards[14];
        player04PlaceHolder[3].sprite = servingCards[15];


        player02PlaceHolder[3].transform.DOScale(Vector3.one * cardScale, 0.1f).SetEase(Ease.Linear);
        player02PlaceHolder[3].transform.DOMove(servingPlayer02PlaceHolder[3].transform.position, 0.5f).SetEase(Ease.InOutSine).OnComplete(() =>
        {
            player01PlaceHolder[3].transform.DOScale(Vector3.one * cardScale, 0.1f).SetEase(Ease.Linear);
            player01PlaceHolder[3].transform.DOMove(servingPlayer01PlaceHolder[3].transform.position, 0.5f).SetEase(Ease.OutQuad).OnComplete(() =>
            {
                player04PlaceHolder[3].transform.DOScale(Vector3.one * cardScale, 0.1f).SetEase(Ease.Linear);
                player04PlaceHolder[3].transform.DOMove(servingPlayer04PlaceHolder[3].transform.position, 0.5f).SetEase(Ease.InSine).OnComplete(() =>
                {
                    player03PlaceHolder[3].transform.DOScale(Vector3.one * cardScale, 0.1f).SetEase(Ease.Linear);
                    player03PlaceHolder[3].transform.DOMove(servingPlayer03PlaceHolder[3].transform.position, 0.5f).SetEase(Ease.OutSine);
                    FourthAndFifthSeq();
                });
            });
        });
    }

    public void FourthAndFifthSeq()
    {
        StartCoroutine(SeqFour());
    }

    private IEnumerator SeqFour()
    {
        yield return new WaitForSeconds(waitTimeAmount);

        FifthCardServingFunc();
    }

    public void FifthCardServingFunc()
    {
        player01PlaceHolder[4].sprite = servingCards[16];
        player02PlaceHolder[4].sprite = servingCards[17];
        player03PlaceHolder[4].sprite = servingCards[18];
        player04PlaceHolder[4].sprite = servingCards[19];
        SoundManager.instance.audioSource.PlayOneShot(SoundManager.instance.cardServingClip, 1);

        player02PlaceHolder[4].transform.DOScale(Vector3.zero * cardScale, 0.1f).SetEase(Ease.Linear);
        player02PlaceHolder[4].transform.DOMove(servingPlayer02PlaceHolder[4].transform.position, 0.5f).SetEase(Ease.InOutSine).OnComplete(() =>
        {
            player01PlaceHolder[4].transform.DOScale(Vector3.zero * cardScale, 0.1f).SetEase(Ease.Linear);
            player01PlaceHolder[4].transform.DOMove(servingPlayer01PlaceHolder[4].transform.position, 0.5f).SetEase(Ease.OutQuad).OnComplete(() =>
            {
                player04PlaceHolder[4].transform.DOScale(Vector3.zero * cardScale, 0.1f).SetEase(Ease.Linear);
                player04PlaceHolder[4].transform.DOMove(servingPlayer04PlaceHolder[4].transform.position, 0.5f).SetEase(Ease.InSine).OnComplete(() =>
                {
                    player03PlaceHolder[4].transform.DOScale(Vector3.zero * cardScale, 0.1f).SetEase(Ease.Linear);
                    player03PlaceHolder[4].transform.DOMove(servingPlayer03PlaceHolder[4].transform.position, 0.5f).SetEase(Ease.OutSine);
                    //PlayerController1.instance.RepositionPlayer1Cards();
                    ShowBidPanel();
                    isAllCardServed = true;
                    OnAllCardServed?.Invoke();
                });
            });
        });
    }


    public void ShowBidPanel()
    {
        biddingPanel.transform.DOScale(Vector3.one, 0.5f).SetEase(Ease.OutBack).OnComplete(() =>
        {
            // Start bidding now that all cards are dealt
            BiddingManager.instance.StartBidding();
        });
    }

    public void DisableBidPanel()
    {
        biddingPanel.transform.DOScale(Vector3.zero, 0.5f).SetEase(Ease.OutBack);
    }


    public void ShowTrumpPanelFunc()
    {
        firstTrumpPanel.transform.DOScale(Vector3.one, 1.1f).SetEase(Ease.OutSine).OnComplete(() =>
        {
            //nextDealButton.gameObject.SetActive(true);
        });
    }





    public void ShowFirstTrump()
    {
        for (int k = 19; k < card.allCardSprite.Count; k++)
        {
            firstTrumpCards = card.allCardSprite[Random.Range(20, k)];
            firstTrumpCardsRenderer.sprite = firstTrumpCards;

            firstTrumpCardsRenderer.DOColor(Color.cyan, 0.7f).OnComplete(() =>
            {
                firstTrumpCardsRenderer.transform.DOScale(Vector3.one * cardScale, 0.5f).SetEase(Ease.Linear);
                firstTrumpCardsRenderer.transform.DOMove(new Vector3(0.12f, -1.23f, 0), 0.5f).OnComplete(() =>
                {
                    firstTrumpDeciding.gameObject.SetActive(true);
                    StartCoroutine(FirstTrumpPanelWait());
                });
            });
        }
    }

    private IEnumerator FirstTrumpPanelWait()
    {
        yield return new WaitForSeconds(2);
        fourthPlayerPassedText.gameObject.SetActive(true);
        firstTrumpPanel.transform.DOScale(Vector3.one * 2.5f, 1.1f).SetEase(Ease.OutSine).OnComplete(() =>
        {
            firstTrumpCardsImage.sprite = firstTrumpCards;
            firstTrumpText.text = "This candidate suit is " + firstTrumpCards.name;
            firstTrumpDeciding.gameObject.SetActive(false);
            FirstTrumpCardText();
            PlayerController1.instance.RepositionCards();
        });
    }


    public void FirstTrumpCardText()
    {
        if (firstTrumpCards.name == "Heart" + cardNumb)
        {
            firstTrumpText.text = "Heart";
        }
        else if (firstTrumpCards.name == "Spade" + cardNumb)
        {
            firstTrumpText.text = "Spade";
        }
        else if (firstTrumpCards.name == "Club" + cardNumb)
        {
            firstTrumpText.text = "Club";
        }
        else if (firstTrumpCards.name == "Diamond" + cardNumb)
        {
            firstTrumpText.text = "Diamond";
        }
    }

    public void PassFirstTrump()
    {
        playerPassedText.gameObject.transform.DOScale(Vector3.one, 0.3f).OnComplete(() =>
        {
            firstTrumpCardsRenderer.gameObject.SetActive(false);
            firstTrumpPanel.gameObject.transform.DOScale(Vector3.zero, 0.3f).SetEase(Ease.InQuad).OnComplete(() =>
            {
                //playerController2.DecideTrumpOrPass();
                StartCoroutine(PassedFirstTrumpSeq());
            });
        });
    }


    public void OnClickNextDeal()
    {
        FifthAndSixthAgainSeq();
    }

    public void FifthAndSixthAgainSeq()
    {
        StartCoroutine(SeqFifthAgain());
    }

    private IEnumerator SeqFifthAgain()
    {
        yield return new WaitForSeconds(waitTimeAmount);
        FifthCardServingAgainFunc();
        nextDealButton.gameObject.SetActive(false);
    }

    public void FifthCardServingAgainFunc()
    {
        SoundManager.instance.audioSource.PlayOneShot(SoundManager.instance.cardServingClip, 1);
        player02PlaceHolder[4].transform.DOScale(Vector3.one * cardScale, 0.1f).SetEase(Ease.Linear);
        player02PlaceHolder[4].transform.DOMove(servingPlayer02PlaceHolder[4].transform.position, 0.5f).SetEase(Ease.InOutSine).OnComplete(() =>
        {
            player01PlaceHolder[4].transform.DOScale(Vector3.one * cardScale, 0.1f).SetEase(Ease.Linear);
            player01PlaceHolder[4].transform.DOMove(servingPlayer01PlaceHolder[4].transform.position, 0.5f).SetEase(Ease.OutQuad).OnComplete(() =>
            {
                player04PlaceHolder[4].transform.DOScale(Vector3.one * cardScale, 0.1f).SetEase(Ease.Linear);
                player04PlaceHolder[4].transform.DOMove(servingPlayer04PlaceHolder[4].transform.position, 0.5f).SetEase(Ease.InSine).OnComplete(() =>
                {
                    player03PlaceHolder[4].transform.DOScale(Vector3.one * cardScale, 0.1f).SetEase(Ease.Linear);
                    player03PlaceHolder[4].transform.DOMove(servingPlayer03PlaceHolder[4].transform.position, 0.5f).SetEase(Ease.OutSine);
                    FifthAndSixthSeq();
                    CardEvaluator.AssignCardGroupAndRank(player01PlaceHolder[4].GetComponent<CardSwipeController>());

                });
            });
        });
    }

    public void FifthAndSixthSeq()
    {
        StartCoroutine(SeqSix());
    }

    private IEnumerator SeqSix()
    {
        yield return new WaitForSeconds(waitTimeAmount);
        SixthCardServingFunc();
    }



    public void SixthCardServingFunc()
    {
        player01PlaceHolder[5].sprite = servingCards[20];
        player02PlaceHolder[5].sprite = servingCards[21];
        player03PlaceHolder[5].sprite = servingCards[22];
        player04PlaceHolder[5].sprite = servingCards[23];


        player02PlaceHolder[5].transform.DOScale(Vector3.one * cardScale, 0.1f).SetEase(Ease.Linear);
        player02PlaceHolder[5].transform.DOMove(servingPlayer02PlaceHolder[5].transform.position, 0.5f).SetEase(Ease.InOutSine).OnComplete(() =>
        {
            player01PlaceHolder[5].transform.DOScale(Vector3.one * cardScale, 0.1f).SetEase(Ease.Linear);
            player01PlaceHolder[5].transform.DOMove(servingPlayer01PlaceHolder[5].transform.position, 0.5f).SetEase(Ease.OutQuad).OnComplete(() =>
            {
                player04PlaceHolder[5].transform.DOScale(Vector3.one * cardScale, 0.1f).SetEase(Ease.Linear);
                player04PlaceHolder[5].transform.DOMove(servingPlayer04PlaceHolder[5].transform.position, 0.5f).SetEase(Ease.InSine).OnComplete(() =>
                {
                    player03PlaceHolder[5].transform.DOScale(Vector3.one * cardScale, 0.1f).SetEase(Ease.Linear);
                    player03PlaceHolder[5].transform.DOMove(servingPlayer03PlaceHolder[5].transform.position, 0.5f).SetEase(Ease.OutSine);
                    SixthAndSeventhSeq();
                    CardEvaluator.AssignCardGroupAndRank(player01PlaceHolder[5].GetComponent<CardSwipeController>());

                });
            });
        });
    }

    public void SixthAndSeventhSeq()
    {
        StartCoroutine(SeqSeventh());
    }

    private IEnumerator SeqSeventh()
    {
        yield return new WaitForSeconds(waitTimeAmount);
        SeventhCardServingFunc();
    }


    public void SeventhCardServingFunc()
    {
        player01PlaceHolder[6].sprite = servingCards[24];
        player02PlaceHolder[6].sprite = servingCards[25];
        player03PlaceHolder[6].sprite = servingCards[26];
        player04PlaceHolder[6].sprite = servingCards[27];

        SoundManager.instance.audioSource.PlayOneShot(SoundManager.instance.cardServingClip, 1);
        player02PlaceHolder[6].transform.DOScale(Vector3.one * cardScale, 0.1f).SetEase(Ease.Linear);
        player02PlaceHolder[6].transform.DOMove(servingPlayer02PlaceHolder[6].transform.position, 0.5f).SetEase(Ease.InOutSine).OnComplete(() =>
        {
            player01PlaceHolder[6].transform.DOScale(Vector3.one * cardScale, 0.1f).SetEase(Ease.Linear);
            player01PlaceHolder[6].transform.DOMove(servingPlayer01PlaceHolder[6].transform.position, 0.5f).SetEase(Ease.OutQuad).OnComplete(() =>
            {
                player04PlaceHolder[6].transform.DOScale(Vector3.one * cardScale, 0.1f).SetEase(Ease.Linear);
                player04PlaceHolder[6].transform.DOMove(servingPlayer04PlaceHolder[6].transform.position, 0.5f).SetEase(Ease.InSine).OnComplete(() =>
                {
                    player03PlaceHolder[6].transform.DOScale(Vector3.one * cardScale, 0.1f).SetEase(Ease.Linear);
                    player03PlaceHolder[6].transform.DOMove(servingPlayer03PlaceHolder[6].transform.position, 0.5f).SetEase(Ease.OutSine);
                    SevnthAndEightSeq();
                    CardEvaluator.AssignCardGroupAndRank(player01PlaceHolder[6].GetComponent<CardSwipeController>());

                });
            });
        });
    }


    public void SevnthAndEightSeq()
    {
        StartCoroutine(SeqEighth());
    }

    private IEnumerator SeqEighth()
    {
        yield return new WaitForSeconds(waitTimeAmount);
        EighthCardServingFunc();
    }



    public void EighthCardServingFunc()
    {
        player01PlaceHolder[7].sprite = servingCards[28];
        player02PlaceHolder[7].sprite = servingCards[29];
        player03PlaceHolder[7].sprite = servingCards[30];
        player04PlaceHolder[7].sprite = servingCards[31];


        player02PlaceHolder[7].transform.DOScale(Vector3.one * cardScale, 0.1f).SetEase(Ease.Linear);
        player02PlaceHolder[7].transform.DOMove(servingPlayer02PlaceHolder[7].transform.position, 0.5f).SetEase(Ease.InOutSine).OnComplete(() =>
        {
            player01PlaceHolder[7].transform.DOScale(Vector3.one * cardScale, 0.1f).SetEase(Ease.Linear);
            player01PlaceHolder[7].transform.DOMove(servingPlayer01PlaceHolder[7].transform.position, 0.5f).SetEase(Ease.OutQuad).OnComplete(() =>
            {
                player04PlaceHolder[7].transform.DOScale(Vector3.one * cardScale, 0.1f).SetEase(Ease.Linear);
                player04PlaceHolder[7].transform.DOMove(servingPlayer04PlaceHolder[7].transform.position, 0.5f).SetEase(Ease.InSine).OnComplete(() =>
                {
                    player03PlaceHolder[7].transform.DOScale(Vector3.one * cardScale, 0.1f).SetEase(Ease.Linear);
                    player03PlaceHolder[7].transform.DOMove(servingPlayer03PlaceHolder[7].transform.position, 0.5f).SetEase(Ease.OutSine);
                    CardEvaluator.AssignCardGroupAndRank(player01PlaceHolder[7].GetComponent<CardSwipeController>());
                    Debug.Log("At Last card serve assign Card Rank");
                    ShowPlaySingleHandPanel();
                });
            });
        });
    }


    public void ShowPlaySingleHandPanel()
    {
        playSingleHandPanel.transform.DOScale(Vector3.one, 0.7f).SetEase(Ease.OutSine);
        playerController1.RepositionCards();
        Debug.Log("Play single hand Panel");
    }



    public IEnumerator PassedSecondPlayerTrumpSeq()
    {
        yield return new WaitForSeconds(1);

        secondPlayerPassedText.gameObject.transform.DOScale(Vector3.one, 0.3f);

        //ShowSecondTrump(cardNumb);
    }

    public void OrderItUp_FirstTrump()
    {
        makeSecondTrumpText.text = "Selected Trump is " + firstTrumpText.text;
        OnSelectedTrump?.Invoke();
        StartCoroutine(DisableTrumpTextWait());
        firstTrumpPanel.gameObject.transform.DOScale(Vector3.zero, 0.3f).SetEase(Ease.InQuad);
        firstTrumpCardsRenderer.gameObject.SetActive(false);
        firstPlayerClub.SetActive(true);
        secondTrumpSelectedText.text = "Club";

    }


    public IEnumerator PassedFirstTrumpSeq()
    {
        yield return new WaitForSeconds(1);
        secondPlayerPassedText.gameObject.transform.DOScale(Vector3.one, 0.3f);
        yield return new WaitForSeconds(1);
        thirdPlayerPassedText.gameObject.transform.DOScale(Vector3.one, 0.3f);
        yield return new WaitForSeconds(1);
        //playerController4.DecideTrumpOrPass();
        fourthPlayerPassedText.gameObject.transform.DOScale(Vector3.one, 0.3f);
        yield return new WaitForSeconds(1);
        ShowSecondTrump(cardNumb);
        clubChosenIcon.SetActive(false);
    }

    public void ShowSecondTrump(int cardNumb)
    {
        secondTrumpPanel.transform.DOScale(Vector3.one * 2.5f, 0.5f).SetEase(Ease.InQuad).OnComplete(() =>
        {
            playerPassedText.gameObject.SetActive(false);
            secondPlayerPassedText.gameObject.SetActive(false);
            thirdPlayerPassedText.gameObject.SetActive(false);
            fourthPlayerPassedText.gameObject.SetActive(false);
        });
    }


    public void OnClickChoseClubForSecondTrump()
    {
        isClubChosenForTrump = true;
        isSpadeChosenForTrump = false;
        isHeartChosenForTrump = false;
        isDiamondChosenForTrump = false;
        clubChosenIcon.SetActive(true);
        heartChosenIcon.SetActive(false);
        spadeChosenIcon.SetActive(false);
        diamondChosenIcon.SetActive(false);
        seventhSelectedTickSign.SetActive(false);
        jokerSelectedTickSign.SetActive(false);
        secondTrumpSelectedText.text = "Club";
        BiddingManager.instance.showTrumpType.text = "Club";
        clubSelectedCardSprite.SetActive(true);
        spadeSelectedCardSprite.SetActive(false);
        diamondSelectedCardSprite.SetActive(false);
        heartSelectedCardSprite.SetActive(false);
        jokerSelectedCardSprite.SetActive(false);
        seventhSelectedCardSprite.SetActive(false);

    }


    public void OnClickChoseSpadeForSecondTrump()
    {
        isClubChosenForTrump = false;
        isSpadeChosenForTrump = true;
        isHeartChosenForTrump = false;
        isDiamondChosenForTrump = false;
        clubChosenIcon.SetActive(false);
        heartChosenIcon.SetActive(false);
        spadeChosenIcon.SetActive(true);
        diamondChosenIcon.SetActive(false);
        seventhSelectedTickSign.SetActive(false);
        jokerSelectedTickSign.SetActive(false);
        secondTrumpSelectedText.text = "Spade";
        BiddingManager.instance.showTrumpType.text = "Spade";
        clubSelectedCardSprite.SetActive(false);
        spadeSelectedCardSprite.SetActive(true);
        diamondSelectedCardSprite.SetActive(false);
        heartSelectedCardSprite.SetActive(false);
        jokerSelectedCardSprite.SetActive(false);
        seventhSelectedCardSprite.SetActive(false);
    }

    public void OnClickChoseDiamondForSecondTrump()
    {
        isClubChosenForTrump = false;
        isSpadeChosenForTrump = false;
        isHeartChosenForTrump = false;
        isDiamondChosenForTrump = true;
        clubChosenIcon.SetActive(false);
        heartChosenIcon.SetActive(false);
        spadeChosenIcon.SetActive(false);
        diamondChosenIcon.SetActive(true);
        seventhSelectedTickSign.SetActive(false);
        jokerSelectedTickSign.SetActive(false);
        secondTrumpSelectedText.text = "Diamond";
        BiddingManager.instance.showTrumpType.text = "Diamond";
        clubSelectedCardSprite.SetActive(false);
        spadeSelectedCardSprite.SetActive(false);
        diamondSelectedCardSprite.SetActive(true);
        heartSelectedCardSprite.SetActive(false);
        jokerSelectedCardSprite.SetActive(false);
        seventhSelectedCardSprite.SetActive(false);
    }

    public void OnClickChoseHeartForSecondTrump()
    {
        isClubChosenForTrump = false;
        isSpadeChosenForTrump = false;
        isHeartChosenForTrump = true;
        isDiamondChosenForTrump = false;
        clubChosenIcon.SetActive(false);
        heartChosenIcon.SetActive(true);
        spadeChosenIcon.SetActive(false);
        diamondChosenIcon.SetActive(false);
        seventhSelectedTickSign.SetActive(false);
        jokerSelectedTickSign.SetActive(false);
        secondTrumpSelectedText
            .text = "Heart";
        BiddingManager.instance.showTrumpType.text = "Heart";
        clubSelectedCardSprite.SetActive(false);
        spadeSelectedCardSprite.SetActive(false);
        diamondSelectedCardSprite.SetActive(false);
        heartSelectedCardSprite.SetActive(true);
        jokerSelectedCardSprite.SetActive(false);
        seventhSelectedCardSprite.SetActive(false);
    }


    public void OnClickChose7thForSecondTrump()
    {
        isClubChosenForTrump = false;
        isSpadeChosenForTrump = false;
        isHeartChosenForTrump = true;
        isDiamondChosenForTrump = false;
        clubChosenIcon.SetActive(false);
        heartChosenIcon.SetActive(false);
        spadeChosenIcon.SetActive(false);
        diamondChosenIcon.SetActive(false);
        seventhSelectedTickSign.SetActive(true);
        jokerSelectedTickSign.SetActive(false);
        secondTrumpSelectedText
            .text = "7th";
        BiddingManager.instance.showTrumpType.text = "7th";
        clubSelectedCardSprite.SetActive(false);
        spadeSelectedCardSprite.SetActive(false);
        diamondSelectedCardSprite.SetActive(false);
        heartSelectedCardSprite.SetActive(false);
        jokerSelectedCardSprite.SetActive(false);
        seventhSelectedCardSprite.SetActive(true);
    }

    public void OnClickChoseJokerForSecondTrump()
    {
        isClubChosenForTrump = false;
        isSpadeChosenForTrump = false;
        isHeartChosenForTrump = true;
        isDiamondChosenForTrump = false;
        clubChosenIcon.SetActive(false);
        heartChosenIcon.SetActive(false);
        spadeChosenIcon.SetActive(false);
        diamondChosenIcon.SetActive(false);
        seventhSelectedTickSign.SetActive(false);
        jokerSelectedTickSign.SetActive(true);
        secondTrumpSelectedText
            .text = "Joker";
        BiddingManager.instance.showTrumpType.text = "Joker";
        clubSelectedCardSprite.SetActive(false);
        spadeSelectedCardSprite.SetActive(false);
        diamondSelectedCardSprite.SetActive(false);
        heartSelectedCardSprite.SetActive(false);
        jokerSelectedCardSprite.SetActive(true);
        seventhSelectedCardSprite.SetActive(false);
    }

    //public void OnClickSetUpTrump()
    //{
    //    firstTrumpPanel.gameObject.transform.DOScale(Vector3.zero, 0.3f).SetEase(Ease.Linear).OnComplete(() =>
    //    {
    //        BiddingManager.instance.isItPlayerTrumpTurn = true;
    //        BiddingManager.instance.isEastSetTrump = true;

    //        StartCoroutine(DelayTrumpResultPanel29());
    //    });
    //}
    public void OnClickSetUpTrump()
    {
        firstTrumpPanel.gameObject.transform.DOScale(Vector3.zero, 0.3f).SetEase(Ease.Linear).OnComplete(() =>
        {
            BiddingManager.instance.isItPlayerTrumpTurn = true;
            BiddingManager.instance.isEastSetTrump = true;

            // Set trumpCardGroup from P1's selected suit
            string selected = BiddingManager.instance.showTrumpType.text.Trim();
            trumpText29.text = selected;
            trumpCardGroup = selected switch
            {
                "Heart" => CardGroup.Heart,
                "Club" => CardGroup.Club,
                "Diamond" => CardGroup.Diamond,
                "Spade" => CardGroup.Spade,
                _ => CardGroup.None
            };
            Debug.Log($"[Trump] P1 confirmed trump: {trumpCardGroup}");

            StartCoroutine(DelayTrumpResultPanel29());
        });
    }

    public void OnClickPlaySingleHand_YESButton()
    {

    }

    public void OnClickPlaySingleHand_NoButton()
    {
        playSingleHandPanel.transform.DOScale(Vector3.zero, 0.5f).SetEase(Ease.OutSine).OnComplete(() =>
        {
            playerController1.RepositionCards();
        });
        PlayerTurnSystem.instance.PlayTurnAfterTrumpSelected();
    }

    private IEnumerator DelayTrumpResultPanel29()
    {
        yield return new WaitForSeconds(0.9f);
        BiddingManager.instance.ShowTrumpResult29();
        BiddingManager.instance.showTargetPoint.text = (BiddingManager.instance.highestBid).ToString();
        BiddingManager.instance.topBidValue = BiddingManager.instance.highestBid;
        BiddingManager.instance.topBidValueText.text = "You Bid : " + (BiddingManager.instance.topBidValue).ToString();
        BiddingManager.instance.showTrumpResultText.text = "You Set Trump";
    }

    public void OnClickRevealTrumpButton29()
    {
        if (!BiddingManager.instance.isPlayerRevealTrump && !playerController1.hasLead && TrickManager.instance.isPlayerServedCard)
        {
            trumpBackSprite.SetActive(false);

            RevealTrumpFunc();
            ApplyNewPlayerNumberAccorTrumpCardFn();
            BiddingManager.instance.isPlayerRevealTrump = true;
            BiddingManager.instance.showTrumpTypeAtRevealTrump.text = BiddingManager.instance.showTrumpType.text;

            BiddingManager.instance.showTrumpTypeAtRevealTrump.text = BiddingManager.instance.showTrumpType.text;
            if (trumpRevealPopup != null) trumpRevealPopup.Show(0, trumpCardGroup.ToString());
        }

    }

    public void ApplyNewPlayerNumberAccorTrumpCardFn()
    {
        foreach (var card in TrickManager.instance.currentTrick)
        {
            CardEvaluator.EvaluateCardValue(card, GetPlayerName(card.ownerIndex), trumpCardGroup);
        }

        //CardEvaluator.EvaluateCardValue(TrickManager.instance.currentTrick[0], "Player1", trumpCardGroup);
        //CardEvaluator.EvaluateCardValue(TrickManager.instance.currentTrick[1], "Player2" , trumpCardGroup);
        //CardEvaluator.EvaluateCardValue(TrickManager.instance.currentTrick[2], "Player3", trumpCardGroup);
        //CardEvaluator.EvaluateCardValue(TrickManager.instance.currentTrick[3], "Player4", trumpCardGroup);
    }

    private string GetPlayerName(int index)
    {
        if (index == 0) return "Player1";
        if (index == 1) return "Player2";
        if (index == 2) return "Player3";
        if (index == 3) return "Player4";

        return "";
    }

    public void RevealTrumpFunc()
    {
        StartCoroutine(DelayTrumpCardGroupText());
    }

    /// <summary>
    /// Called automatically when an AI player plays a trump card
    /// because they couldn't follow the lead suit.
    /// </summary>
    public void RevealTrumpForAI(int revealingPlayerIndex = 1)
    {
        if (BiddingManager.instance.isPlayerRevealTrump) return;

        // Set trump text from the actual trumpCardGroup enum — not the other way around
        string trumpName = trumpCardGroup.ToString();
        if (string.IsNullOrEmpty(trumpName) || trumpCardGroup == CardGroup.None)
        {
            Debug.LogWarning("[Trump] trumpCardGroup is None — trump not set yet!");
            return;
        }

        BiddingManager.instance.showTrumpTypeAtRevealTrump.text = trumpName;
        BiddingManager.instance.showTrumpType.text = trumpName;
        BiddingManager.instance.isPlayerRevealTrump = true;

        trumpBackSprite.SetActive(false);
        RevealTrumpFunc();
        ApplyNewPlayerNumberAccorTrumpCardFn();

        if (trumpRevealPopup != null) trumpRevealPopup.Show(revealingPlayerIndex, trumpCardGroup.ToString());

        Debug.Log($"[Trump] AI revealed trump: {trumpCardGroup}");
    }

    private IEnumerator DelayTrumpCardGroupText()
    {
        yield return new WaitForSeconds(0.3f);

        MarkTrump_Player1();
        MarkTrump_AI2();

        MarkTrump_AI3();
        MarkTrump_AI4();


    }

    private void MarkTrump_Player1()
    {
        foreach (var cardObj in playerController1.cardsOnHand)
        {
            var card = cardObj.GetComponent<CardSwipeController>();
            card.isItTrumpCardGroup =
                card.cardNameByGroup == trumpText29.text;
        }
    }

    private void MarkTrump_AI2()
    {
        foreach (var cardObj in playerController2.cardsOnHand)
        {
            var card = cardObj.GetComponent<CardSwipeController>();
            card.isItTrumpCardGroup =
                card.cardNameByGroup == trumpText29.text;
        }
    }

    private void MarkTrump_AI3()
    {
        foreach (var cardObj in playerController3.cardsOnHand)
        {
            var card = cardObj.GetComponent<CardSwipeController>();
            card.isItTrumpCardGroup =
                card.cardNameByGroup == trumpText29.text;
        }
    }

    private void MarkTrump_AI4()
    {
        foreach (var cardObj in playerController4.cardsOnHand)
        {
            var card = cardObj.GetComponent<CardSwipeController>();
            card.isItTrumpCardGroup =
                card.cardNameByGroup == trumpText29.text;
        }
    }




    public bool IsHuman(int playerIndex)
    {
        return playerIndex == 0;
    }


    public GameObject GetAIByPlayerIndex(int index)
    {
        return aiPlayers[index - 1];
    }

    public GameObject GetAIByPlayerIndex2(int playerIndex)
    {

        int aiIndex = playerIndex - 1;

        if (aiIndex < 0 || aiIndex >= aiPlayers.Count)
            return null;

        return aiPlayers[aiIndex];
    }


    public void OnClickMakeSecondTrump()
    {
        secondTrumpPanel.gameObject.transform.DOScale(Vector3.zero, 0.3f).SetEase(Ease.Linear).OnComplete(() =>
        {
            makeSecondTrumpText.text = "Selected Trump is " + secondTrumpSelectedText.text;
            OnSelectedTrump?.Invoke();
            StartCoroutine(DisableTrumpTextWait());

        });
    }


    public IEnumerator DisableTrumpTextWait()
    {
        yield return new WaitForSeconds(1);
        makeSecondTrumpText.gameObject.SetActive(false);
        yield return new WaitForSeconds(1);
        isFinalTrumpSelescted = true;
        TrumpIconSetupForAll();
        OnFinalTrumpSelected?.Invoke();

    }

    public void OnFinalTrumpSelectedFunc()
    {
        isFinalTrumpSelescted = true;
        OnSelectedTrump?.Invoke();
        OnFinalTrumpSelected?.Invoke();
    }


    public void TrumpIconSetupForPlayer(int playerIndex, CardGroup trump)
    {
        firstPlayerHeart.SetActive(false);
        secondPlayerHeart.SetActive(false);
        thirdPlayerHeart.SetActive(false);
        fourthPlayerHeart.SetActive(false);

        firstPlayerClub.SetActive(false);
        secondPlayerClub.SetActive(false);
        thirdPlayerClub.SetActive(false);
        fourthPlayerClub.SetActive(false);

        firstPlayerDiamond.SetActive(false);
        secondPlayerDiamond.SetActive(false);
        thirdPlayerDiamond.SetActive(false);
        fourthPlayerDiamond.SetActive(false);

        firstPlayerSpade.SetActive(false);
        secondPlayerSpade.SetActive(false);
        thirdPlayerSpade.SetActive(false);
        fourthPlayerSpade.SetActive(false);

        switch (playerIndex)
        {
            case 0:
                ShowTrumpIcon(firstPlayerHeart, firstPlayerClub, firstPlayerDiamond, firstPlayerSpade, trump);
                break;
            case 1:
                ShowTrumpIcon(secondPlayerHeart, secondPlayerClub, secondPlayerDiamond, secondPlayerSpade, trump);
                break;
            case 2:
                ShowTrumpIcon(thirdPlayerHeart, thirdPlayerClub, thirdPlayerDiamond, thirdPlayerSpade, trump);
                break;
            case 3:
                ShowTrumpIcon(fourthPlayerHeart, fourthPlayerClub, fourthPlayerDiamond, fourthPlayerSpade, trump);
                break;
        }
    }

    private void ShowTrumpIcon(GameObject heart, GameObject club, GameObject diamond, GameObject spade, CardGroup trump)
    {
        switch (trump)
        {
            case CardGroup.Heart:
                heart.SetActive(true);
                break;
            case CardGroup.Club:
                club.SetActive(true);
                break;
            case CardGroup.Diamond:
                diamond.SetActive(true);
                break;
            case CardGroup.Spade:
                spade.SetActive(true);
                break;
        }
    }



    public void TrumpIconSetupForAll()
    {
        if (secondTrumpSelectedText.text == "Heart")
        {
            firstPlayerHeart.SetActive(true);
            //secondPlayerHeart.SetActive(true);
            //thirdPlayerHeart.SetActive(true);
            //fourthPlayerHeart.SetActive(true);
            //
            firstPlayerClub.SetActive(false);
            //secondPlayerClub.SetActive(false);
            //thirdPlayerClub.SetActive(false);
            //fourthPlayerClub.SetActive(false);
            //
            firstPlayerDiamond.SetActive(false);
            //secondPlayerDiamond.SetActive(false);
            //thirdPlayerDiamond.SetActive(false);
            //fourthPlayerDiamond.SetActive(false);
            //
            firstPlayerSpade.SetActive(false);
            //secondPlayerSpade.SetActive(false);
            //thirdPlayerSpade.SetActive(false);
            //fourthPlayerSpade.SetActive(false);
        }
        else if (secondTrumpSelectedText.text == "Club")
        {
            firstPlayerClub.SetActive(true);
            //secondPlayerClub.SetActive(true);
            //thirdPlayerClub.SetActive(true);
            //fourthPlayerClub.SetActive(true);
            //
            firstPlayerDiamond.SetActive(false);
            //secondPlayerDiamond.SetActive(false);
            //thirdPlayerDiamond.SetActive(false);
            //fourthPlayerDiamond.SetActive(false);
            //
            firstPlayerSpade.SetActive(false);
            //secondPlayerSpade.SetActive(false);
            //thirdPlayerSpade.SetActive(false);
            //fourthPlayerSpade.SetActive(false);
            //
            firstPlayerHeart.SetActive(false);
            //secondPlayerHeart.SetActive(false);
            //thirdPlayerHeart.SetActive(false);
            //fourthPlayerHeart.SetActive(false);
        }
        else if (secondTrumpSelectedText.text == "Diamond")
        {
            firstPlayerDiamond.SetActive(true);
            //secondPlayerDiamond.SetActive(true);
            //thirdPlayerDiamond.SetActive(true);
            //fourthPlayerDiamond.SetActive(true);
            //
            firstPlayerSpade.SetActive(false);
            //secondPlayerSpade.SetActive(false);
            //thirdPlayerSpade.SetActive(false);
            //fourthPlayerSpade.SetActive(false);
            //
            firstPlayerHeart.SetActive(false);
            //secondPlayerHeart.SetActive(false);
            //thirdPlayerHeart.SetActive(false);
            //fourthPlayerHeart.SetActive(false);
            //
            firstPlayerClub.SetActive(false);
            //    secondPlayerClub.SetActive(false);
            //    thirdPlayerClub.SetActive(false);
            //    fourthPlayerClub.SetActive(false);
        }
        else if (secondTrumpSelectedText.text == "Spade")
        {
            firstPlayerSpade.SetActive(true);
            //secondPlayerSpade.SetActive(true);
            //thirdPlayerSpade.SetActive(true);
            //fourthPlayerSpade.SetActive(true);
            ////
            firstPlayerHeart.SetActive(false);
            //secondPlayerHeart.SetActive(false);
            //thirdPlayerHeart.SetActive(false);
            //fourthPlayerHeart.SetActive(false);
            //
            firstPlayerClub.SetActive(false);
            //secondPlayerClub.SetActive(false);
            //thirdPlayerClub.SetActive(false);
            //fourthPlayerClub.SetActive(false);
            //
            firstPlayerDiamond.SetActive(false);
            //secondPlayerDiamond.SetActive(false);
            //thirdPlayerDiamond.SetActive(false);
            //fourthPlayerDiamond.SetActive(false);
        }
    }





    public void SetTrumpFromBid(TrumpGroup trump)
    {
        trumpCardGroup = trump switch
        {
            TrumpGroup.Spade => CardGroup.Spade,
            TrumpGroup.Club => CardGroup.Club,
            TrumpGroup.Heart => CardGroup.Heart,
            TrumpGroup.Diamond => CardGroup.Diamond,
            _ => CardGroup.None
        };
    }

    //public int GetTotalPoints(List<GameObject> cardsOnHand)
    //{
    //    int totalPoints = 0;
    //    foreach (var card in cardsOnHand)
    //    {
    //        totalPoints += ConvertCardValue(card.GetComponent<CardSwipeController>().playerCardNumber);
    //    }
    //    return totalPoints;
    //}

    public int ConvertCardValue(int cardNumber)
    {
        if (cardNumber == 18 || cardNumber == 8)
            return 3;

        if (cardNumber == 17 || cardNumber == 7)
            return 2;

        if (cardNumber == 16 || cardNumber == 15 || cardNumber == 6 || cardNumber == 5)
            return 1;

        if (cardNumber == 14 || cardNumber == 13 || cardNumber == 12 || cardNumber == 11 ||
            cardNumber == 4 || cardNumber == 3 || cardNumber == 2 || cardNumber == 1)
            return 0;

        return cardNumber;
    }


    public void WinVfxFunc(int spawnPointNumber)
    {
        winVfx[spawnPointNumber].SetActive(true);
        StartCoroutine(ResetWinVfxFunc());
    }

    private IEnumerator ResetWinVfxFunc()
    {
        yield return new WaitForSeconds(2);
        for (int i = 0; i < winVfx.Length; i++)
        {
            winVfx[i].SetActive(false);
        }
    }

    private void UpdatePlayerUI(int playerNum, TextMeshProUGUI scoreText, Text scoreTextAtWinPanel, Text winTextAtWinPanel, Transform uiPosition)
    {
        scoreText.text = (scoreText.text == "" ? "1" : (int.Parse(scoreText.text) + 1).ToString());
        scoreTextAtWinPanel.text = scoreText.text;
        winTextAtWinPanel.text = "Trick winner";
        trickWinnerPosition.position = uiPosition.position;
    }

    private void AddTrickToTeam(int winnerIndex)
    {
        int teamIndex = (winnerIndex % 2);

        if (teamIndex == 0)
        {
            trickWinData.teamAScore = player1Score + player3Score;
            teamA_Score.text = trickWinData.teamAScore.ToString();
        }
        else
        {
            trickWinData.teamBScore = player2Score + player4Score;
            teamB_Score.text = trickWinData.teamBScore.ToString();
        }
        CheckGameWin();
        Debug.Log("Check Game win");
    }


    private void CheckGameWin()
    {
        winScore = BiddingManager.instance.highestBid;
        if (isGameWinChecked && isTrickWinCompleted)
        {
            Debug.Log("Check Win : isGameWinChecked &  isTrickWinCompleted");
            if (BiddingManager.instance.isOurTeamGetBid && !BiddingManager.instance.isTheirTeamGetBid)
            {
                Debug.Log("Check Win : isOurTeamGetBid");
                if (trickWinData.teamAScore >= winScore)
                {
                    Debug.Log("Team A wins the GAME!");

                    gameWinPanel.transform.DOScale(Vector3.one, 0.25f).SetEase(Ease.OutSine).OnComplete(() =>
                    {
                        topBidderText.text = BiddingManager.instance.showTrumpResultText.text;
                    });

                }
                else if (trickWinData.teamAScore <= winScore)
                {
                    Debug.Log("Team A Defeat the GAME!");
                    gameWinPanel.transform.DOScale(Vector3.one, 0.25f).SetEase(Ease.OutSine).OnComplete(() =>
                    {
                        topBidderText.text = BiddingManager.instance.showTrumpResultText.text;
                    });

                }
            }
            else if (!BiddingManager.instance.isOurTeamGetBid && BiddingManager.instance.isTheirTeamGetBid)
            {
                Debug.Log("Check Win : isTheirTeamGetBid");
                if (trickWinData.teamBScore >= winScore)
                {
                    Debug.Log("Team B wins the GAME!");
                    gameWinPanel.transform.DOScale(Vector3.one, 0.25f).SetEase(Ease.OutSine).OnComplete(() =>
                    {
                        topBidderText.text = BiddingManager.instance.showTrumpResultText.text;
                    });

                }
                else if (trickWinData.teamBScore <= winScore)
                {
                    Debug.Log("Team B Defeat the GAME!");
                    gameWinPanel.transform.DOScale(Vector3.one, 0.25f).SetEase(Ease.OutSine).OnComplete(() =>
                    {
                        topBidderText.text = BiddingManager.instance.showTrumpResultText.text;
                    });
                }
            }

        }

    }

    private IEnumerator ResetTeamScoreFunc()
    {
        yield return new WaitForSeconds(1);
        trickWinData.ResetForNewGame();
    }

    private void ShowGameWinPanel(int winningTeam)
    {
        finalGameWinPanel[winningTeam].transform.DOScale(Vector3.one, 0.4f).SetEase(Ease.OutSine).OnComplete(() =>
        {
            trickWinData.ResetForNewGame();
        });
    }





    private IEnumerator ResetGameWinPanel()
    {
        roundWinVfx.GetComponentInParent<ParticleSystem>().Play();
        yield return new WaitForSeconds(2);
        GameWinFunc();
    }

    public void GameWinFunc()
    {
        gameWinPanel.transform.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutSine).OnComplete(() =>
        {
            TrickManager.instance.trickCount = 0;
        });
    }


    public bool DoesPlayerHaveLeadSuit(int playerIndex, CardGroup leadSuit)
    {
        List<GameObject> playerHand = null;

        switch (playerIndex)
        {
            case 0: playerHand = playerController1.cardsOnHand; break;
            case 1: playerHand = playerController2.cardsOnHand; break;
            case 2: playerHand = playerController3.cardsOnHand; break;
            case 3: playerHand = playerController4.cardsOnHand; break;
        }

        if (playerHand == null) return false;

        foreach (var cardObj in playerHand)
        {
            CardSwipeController card = cardObj.GetComponent<CardSwipeController>();
            if (card.cardGroup == leadSuit)
                return true;
        }

        return false;
    }


    public void OnTrickFinished(int winnerIndex)
    {
        //leadCard_Serving_PlayerIndex = winnerIndex;

        WinLogicNew(winnerIndex);
        Debug.Log("Wiiner : " + winnerIndex);
    }


    public void WinLogicNew(int winnerIndex)
    {
        StartCoroutine(DelayWinNumberComparisonNew(winnerIndex));
    }

    private IEnumerator DelayWinNumberComparisonNew(int winnerIndex)
    {

        yield return new WaitForSeconds(0.5f);

        List<CardSwipeController> trickCards = TrickManager.instance.currentTrick;

        isPlayer1WinTheTrick = isPlayer2WinTheTrick = isPlayer3WinTheTrick = isPlayer4WinTheTrick = false;



        //if (trickCards.Count < 4)
        //{
        //    Debug.LogWarning("Trick is not complete yet!");
        //    yield break;
        //}
        //winnerIndex = TrickManager.instance.EvaluateTrickWinner();

        switch (winnerIndex)
        {
            case 0: isPlayer1WinTheTrick = true; break;
            case 1: isPlayer2WinTheTrick = true; break;
            case 2: isPlayer3WinTheTrick = true; break;
            case 3: isPlayer4WinTheTrick = true; break;
        }


        int totalCardNumber = 0;
        foreach (var card in trickCards)
            totalCardNumber += card.playerCardNumber;


        switch (winnerIndex)
        {
            case 0: player1Score += totalCardNumber; trickWinData.player1TrickCount = player1Score; break;
            case 1: player2Score += totalCardNumber; trickWinData.player2TrickCount = player2Score; break;
            case 2: player3Score += totalCardNumber; trickWinData.teamAScore = player3Score; break;
            case 3: player4Score += totalCardNumber; trickWinData.player4TrickCount = player4Score; break;
        }


        UpdateScoreUI(winnerIndex);

        StartCoroutine(DelayTrickWinSeq());
    }

    // ✅ FIXED: Score is added ONCE in DelayWinNumberComparisonNew().
    // UpdateScoreUI only updates the display — no score addition.
    private void UpdateScoreUI(int winnerIndex)
    {
        // Update team point totals
        ourPointValue = player1Score + player3Score;
        theirPointValue = player2Score + player4Score;
        ourPointText.text = ourPointValue.ToString();
        theirPointText.text = theirPointValue.ToString();

        // Update individual score texts and data
        switch (winnerIndex)
        {
            case 0:
                player1ScoreText.text = player1Score.ToString();
                player1ScoreTextAtWinPanel.text = player1Score.ToString();
                player1WinTextAtWinPanel.text = "Trick Winner";
                trickWinData.player1TrickCount = player1Score;
                trickWinData.teamAScore = ourPointValue;
                trickWinnerPosition.position = firstPlayerUiPosition.position;
                AnimateScoreText(player1ScoreText, () => WinVfxFunc(0));
                break;

            case 1:
                player2ScoreText.text = player2Score.ToString();
                player2ScoreTextAtWinPanel.text = player2Score.ToString();
                player2WinTextAtWinPanel.text = "Trick Winner";
                trickWinData.player2TrickCount = player2Score;
                trickWinData.teamBScore = theirPointValue;
                trickWinnerPosition.position = secondPlayerUiPosition.position;
                AnimateScoreText(player2ScoreText, () => WinVfxFunc(1));
                break;

            case 2:
                player3ScoreText.text = player3Score.ToString();
                player3ScoreTextAtWinPanel.text = player3Score.ToString();
                player3WinTextAtWinPanel.text = "Trick Winner";
                trickWinData.teamAScore = ourPointValue;
                trickWinnerPosition.position = thirdPlayerUiPosition.position;
                AnimateScoreText(player3ScoreText, () => WinVfxFunc(2));
                break;

            case 3:
                player4ScoreText.text = player4Score.ToString();
                player4ScoreTextAtWinPanel.text = player4Score.ToString();
                player4WinTextAtWinPanel.text = "Trick Winner";
                trickWinData.player4TrickCount = player4Score;
                trickWinData.teamBScore = theirPointValue;
                trickWinnerPosition.position = fourthPlayerUiPosition.position;
                AnimateScoreText(player4ScoreText, () => WinVfxFunc(3));
                break;
        }

        // Update team score display
        if (teamA_Score != null) teamA_Score.text = ourPointValue.ToString();
        if (teamB_Score != null) teamB_Score.text = theirPointValue.ToString();

        isAllFourCardsSameAsLeadCard = false;
        Debug.Log($"[Score] Team A: {ourPointValue} | Team B: {theirPointValue} | Winner: P{winnerIndex + 1}");
    }

    /// <summary>Bounce animation for score text.</summary>
    private void AnimateScoreText(TextMeshProUGUI text, System.Action onComplete)
    {
        text.GetComponent<RectTransform>()
            .DOScale(new Vector3(1.5f, 1.75f, 1), 0.35f)
            .SetEase(Ease.OutSine)
            .OnComplete(() =>
            {
                text.GetComponent<RectTransform>()
                    .DOScale(Vector3.one, 0.15f)
                    .SetEase(Ease.InSine)
                    .OnComplete(() => onComplete?.Invoke());
            });
    }

    private int GetScoreByWinnerIndex(int winnerIndex)
    {
        switch (winnerIndex)
        {
            case 0: return player1Score;
            case 1: return player2Score;
            case 2: return player3Score;
            case 3: return player4Score;
        }
        return 0;
    }


    public void OnTrickFinishedold(int winnerIndex)
    {

        switch (winnerIndex)
        {
            case 0: player1Score += CalculateTrickPoints(); break;
            case 1: player2Score += CalculateTrickPoints(); break;
            case 2: player3Score += CalculateTrickPoints(); break;
            case 3: player4Score += CalculateTrickPoints(); break;
        }

        WinLogicNew1();
        //UpdateScoreUI();


        StartNextTrick(winnerIndex);
    }


    public void WinLogicNew1()
    {
        StartCoroutine(DelayWinNumberComparisonNew1());
    }

    private IEnumerator DelayWinNumberComparisonNew1()
    {
        maxCardNumber = Mathf.Max(player1CardNumber, player2CardNumber, player3CardNumber, player4CardNumber);

        yield return new WaitForSeconds(1);

        if (player1CardNumber == maxCardNumber)
        {
            isPlayer1WinTheTrick = true;

            ScoreConvertTo29();

            int totalCardNumber = player1CardNumber + player2CardNumber + player3CardNumber + player4CardNumber;

            player1Score += totalCardNumber;

            trickWinData.player1TrickCount = player1Score;

            player1ScoreText.GetComponent<RectTransform>().DOScale(new Vector3(1.5f, 1.75f, 1), 0.35f).SetEase(Ease.OutSine).OnComplete(() =>
            {
                player1ScoreText.GetComponent<RectTransform>().DOScale(Vector3.one, 0.15f).SetEase(Ease.InSine).OnComplete(() =>
                {
                    WinVfxFunc(0);
                    isAllFourCardsSameAsLeadCard = false;
                });

            });
            player1ScoreText.text = player1Score.ToString();
            ourPointValue = player1Score + player3Score;
            ourPointText.text = ourPointValue.ToString();
            player1ScoreTextAtWinPanel.text = player1Score.ToString();
            player1WinTextAtWinPanel.text = "Trick winner";
            trickWinnerPosition.position = firstPlayerUiPosition.position;
        }
        else if (player2CardNumber == maxCardNumber)
        {
            isPlayer2WinTheTrick = true;

            ScoreConvertTo29();


            trickWinData.player2TrickCount = player2Score;

            int totalCardNumber = player1CardNumber + player2CardNumber + player3CardNumber + player4CardNumber;

            player2Score += totalCardNumber;

            trickWinData.player2TrickCount = player2Score;

            player2ScoreText.GetComponent<RectTransform>().DOScale(new Vector3(1.5f, 1.75f, 1), 0.35f).SetEase(Ease.OutSine).OnComplete(() =>
            {
                player2ScoreText.GetComponent<RectTransform>().DOScale(Vector3.one, 0.15f).SetEase(Ease.InSine).OnComplete(() =>
                {
                    WinVfxFunc(1);
                    isAllFourCardsSameAsLeadCard = false;
                });
            });
            player2ScoreText.text = player2Score.ToString();

            theirPointValue = player2Score + player4Score;
            theirPointText.text = theirPointValue.ToString();

            player2ScoreTextAtWinPanel.text = (player2Score.ToString());
            player2WinTextAtWinPanel.text = "Trick winner";
            trickWinnerPosition.position = secondPlayerUiPosition.position;
        }
        else if (player3CardNumber == maxCardNumber)
        {
            isPlayer3WinTheTrick = true;

            ScoreConvertTo29();

            int totalCardNumber = player1CardNumber + player2CardNumber + player3CardNumber + player4CardNumber;

            player3Score += totalCardNumber;

            trickWinData.teamAScore = player3Score;
            player3ScoreText.GetComponent<RectTransform>().DOScale(new Vector3(1.5f, 1.75f, 1), 0.35f).SetEase(Ease.OutSine).OnComplete(() =>
            {
                player3ScoreText.GetComponent<RectTransform>().DOScale(Vector3.one, 0.15f).SetEase(Ease.InSine).OnComplete(() =>
                {
                    WinVfxFunc(2);
                    isAllFourCardsSameAsLeadCard = false;
                });

            });



            player1ScoreText.text = player3Score.ToString();
            player3ScoreTextAtWinPanel.text = (player3Score.ToString());
            ourPointValue = player1Score + player3Score;
            ourPointText.text = ourPointValue.ToString();
            player3WinTextAtWinPanel.text = "Trick winner";
            trickWinnerPosition.position = thirdPlayerUiPosition.position;
        }
        else if (player4CardNumber == maxCardNumber)
        {
            isPlayer4WinTheTrick = true;

            ScoreConvertTo29();


            int totalCardNumber = player1CardNumber + player2CardNumber + player3CardNumber + player4CardNumber;

            player4Score += totalCardNumber;

            trickWinData.player4TrickCount = player4Score;

            player4ScoreText.GetComponent<RectTransform>().DOScale(new Vector3(1.5f, 1.75f, 1), 0.35f).SetEase(Ease.OutSine).OnComplete(() =>
            {
                player4ScoreText.GetComponent<RectTransform>().DOScale(Vector3.one, 0.15f).SetEase(Ease.InSine).OnComplete(() =>
                {
                    WinVfxFunc(3);
                    isAllFourCardsSameAsLeadCard = false;
                });

            });
            player2ScoreText.text = player4Score.ToString();
            theirPointValue = player2Score + player4Score;
            theirPointText.text = theirPointValue.ToString();

            player4ScoreTextAtWinPanel.text = player4Score.ToString();
            player4WinTextAtWinPanel.text = "Trick winner";
            trickWinnerPosition.position = fourthPlayerUiPosition.position;
        }



        winnerIndex = -1;
        if (isPlayer1WinTheTrick) winnerIndex = 0;
        else if (isPlayer2WinTheTrick) winnerIndex = 1;
        else if (isPlayer3WinTheTrick) winnerIndex = 2;
        else if (isPlayer4WinTheTrick) winnerIndex = 3;


        StartCoroutine(DelayTrickWinSeq());
    }


    private IEnumerator DelayTrickWinSeq()
    {
        yield return new WaitForSeconds(0.2f);
        selectedAndServedFisrtPlayer.transform.DOScale(Vector3.zero, 0.53f);
        selectedAndServedFisrtPlayer.transform.DOMove(trickWinnerPosition.position, 0.3f).SetEase(Ease.InOutSine).OnComplete(() =>
        {


            Destroy(selectedAndServedFisrtPlayer, 0.1f);
        });

        selectedAndServedSecondPlayer.transform.DOScale(Vector3.zero, 0.53f);
        selectedAndServedSecondPlayer.transform.DOMove(trickWinnerPosition.position, 0.3f).SetEase(Ease.InOutSine).OnComplete(() =>
        {

            //selectedAndServedSecondPlayer.transform.DOScale(Vector3.zero, 0.01f);
            Destroy(selectedAndServedSecondPlayer, 0.1f);

        });
        selectedAndServedThirdPlayer.transform.DOScale(Vector3.zero, 0.53f);
        selectedAndServedThirdPlayer.transform.DOMove(trickWinnerPosition.position, 0.3f).SetEase(Ease.InOutSine).OnComplete(() =>
        {


            Destroy(selectedAndServedThirdPlayer, 0.1f);
        });
        selectedAndServedFourthPlayer.transform.DOScale(Vector3.zero, 0.53f);
        selectedAndServedFourthPlayer.transform.DOMove(trickWinnerPosition.position, 0.3f).SetEase(Ease.InOutSine).OnComplete(() =>
        {


            Destroy(selectedAndServedFourthPlayer, 0.1f);
        });
        yield return new WaitForSeconds(1);
        ResetTrickSettingsFunc();

        if (TrickManager.instance.trickCount == 16)
        {
            StartCoroutine(ResetGameWinPanel());

            Debug.Log("GameManager Round Win Func");
        }
        else
        {
            TrickWinFunc();
            OnTrickWin?.Invoke();
            Debug.Log("GameManager Trick Win Func");
            //gameWinPanel.transform.DOScale(Vector3.one , 0.35f).SetEase(Ease.OutSine);
        }

        yield return new WaitForSeconds(0.2f);

    }


    public void ScoreConvertTo29()
    {
        player1CardNumber = ConvertCardValue(player1CardNumber);
        player2CardNumber = ConvertCardValue(player2CardNumber);
        player3CardNumber = ConvertCardValue(player3CardNumber);
        player4CardNumber = ConvertCardValue(player4CardNumber);
    }


    private int CalculateTrickPoints()
    {
        int points = 0;
        foreach (var card in TrickManager.instance.currentTrick)
        {
            points += card.playerCardNumber;
        }
        return points;
    }

    private void StartNextTrick(int leadPlayer)
    {
        //TrumpGroup trump = trumpGroup; 
        //TrickManager.instance.StartNewTrick(leadPlayer, trump);
    }



    public void OnClickBackMainMenuButton(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }


    public void ResetTrickSettingsFunc()
    {
        isFinalTrumpSelescted = false;
        isSpadeChosenForTrump = false;
        isClubChosenForTrump = false;
        isHeartChosenForTrump = false;
        isDiamondChosenForTrump = false;

        player1CardNumber = player2CardNumber = player3CardNumber = player4CardNumber = 0;
        maxCardNumber = 0;
        isAllCardServed = false;
        playerController2.ResetForNewTrick();
        playerController3.ResetForNewTrick();
        playerController4.ResetForNewTrick();
        PlayerTurnSystem.instance.ResetAllTurnFlags();

        StartCoroutine(SetTurnDelay());
    }

    private IEnumerator SetTurnDelay()
    {
        yield return new WaitForSeconds(1);

        if (isPlayer1WinTheTrick) PlayerTurnSystem.instance.SetTurn(0);
        else if (isPlayer2WinTheTrick) PlayerTurnSystem.instance.SetTurn(1);
        else if (isPlayer3WinTheTrick) PlayerTurnSystem.instance.SetTurn(2);
        else if (isPlayer4WinTheTrick) PlayerTurnSystem.instance.SetTurn(3);

        yield return new WaitForSeconds(0.5f);
        ResetTrickWinFunc();
    }


    public void TrickWinFunc()
    {
        trickWinPanel.transform.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutSine).OnComplete(() =>
        {
            int currentTrickIndex = winnerIndex + 1;

            trickWinText.text = "PLAYER " + currentTrickIndex + " Win The Trick..!";

            isTrickWinCompleted = true;

            trickWinText.gameObject.transform.DOScale(Vector3.one * 0.75f, 0.2f).SetEase(Ease.OutSine);

            trickWinVfx.GetComponent<ParticleSystem>().Play();


            StartCoroutine(DelayAndContinueNewTrickFunc());
        });
    }

    private IEnumerator DelayAndContinueNewTrickFunc()
    {
        yield return new WaitForSeconds(1);
        //TrickManager.instance.StartNewTrick(0, trumpGroup);
    }

    public void ResetTrickWinFunc()
    {
        trickWinPanel.transform.DOScale(Vector3.zero, 0.31f).SetEase(Ease.OutSine).OnComplete(() =>
        {
            trickWinText.text = string.Empty;
            isPlayer1WinTheTrick = isPlayer2WinTheTrick = isPlayer3WinTheTrick = isPlayer4WinTheTrick = false;
            isTrickWinCompleted = false;
            trickWinText.gameObject.transform.DOScale(Vector3.zero * 0.75f, 0.1f).SetEase(Ease.OutSine);
        });
    }


    public void OnClickAnotherRound()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        if (trickWinData.dealerPlayerIndex <= 2)
        {
            trickWinData.dealerPlayerIndex++;
        }
        else if (trickWinData.dealerPlayerIndex >= 3)
        {
            trickWinData.dealerPlayerIndex = 0;
        }

    }


    public void GameLoseLogic()
    {

    }

}
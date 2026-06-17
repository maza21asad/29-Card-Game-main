using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class CardSwipeController : MonoBehaviour
{
    public static CardSwipeController instance;
   
    public bool isThisObjectClicked;
    public float durationTime;

    private PlayerController1 playerController;

    public string cardName, cardNameByGroup, cardNameByRanking = "Ace";
    public CardGroup cardGroup;
    public CardRank cardRank;
    public TrumpGroup trumpGroup;
    public TrumpCardRank trumpCardRank;
    public PlayerOrderNumber playerOrderNumber;
    public CardColorGroup cardColorGroup;
    public bool isItTrumpCardGroup, isItNormalCardGroup, isCardOnTable;
    public int playerCardNumber;
    public bool isItSameAsLeadCard, isItTrumpCard;
    public int ownerIndex;


    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        playerController = FindAnyObjectByType<PlayerController1>();

        Invoke("AssignCardGroupRankAndValue", 7);
    }


    public void AssignCardGroupRankAndValue()
    {
        CardEvaluator.AssignCardGroupAndRank(this);
        //CardEvaluator.EvaluateCardValue();
    }


    private void OnEnable()
    {
        GameManager.OnCardGroupAssign += GameManager_OnCardGroupAssign;

        //TrickManager.OnGetLeadCard += TrickManager_OnGetLeadCard;

        GameManager.OnTrickWin += GameManager_OnTrickWin;
    }

    private void GameManager_OnTrickWin()
    {
        if (isItSameAsLeadCard)
        {
            isItSameAsLeadCard = false;
        }
    }

    private void TrickManager_OnGetLeadCard()
    {
        if (TrickManager.instance.leadCardGroup == cardGroup)
        {
            isItSameAsLeadCard = true;
        }

    }

    private void OnDisable()
    {
        GameManager.OnCardGroupAssign -= GameManager_OnCardGroupAssign;

        //TrickManager.OnGetLeadCard -= TrickManager_OnGetLeadCard;

        GameManager.OnTrickWin -= GameManager_OnTrickWin;
    }

    private void GameManager_OnCardGroupAssign()
    {
       
       // CardEvaluator.AssignCardGroupAndRank(this);
    }


    public void GetCardName()
    {
        cardName = this.gameObject.GetComponent<SpriteRenderer>().sprite.name;
    }


    

    private void OnMouseEnter()
    {
        playerController.selectedClickedCardGobj = this.gameObject;
        playerController.isThisObjectClicked = true;

        
    }


    private void OnMouseDown()
    {
        
    }

    private void OnMouseExit()
    {
        playerController.isThisObjectClicked = false;
    }


}

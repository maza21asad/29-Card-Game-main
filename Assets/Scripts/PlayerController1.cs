using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class PlayerController1 : MonoBehaviour
{
    public static event Action OnPlayerCardServed;
    public static PlayerController1 instance;

    public List<GameObject> cardsOnHand;
    public GameObject clickVfx;
    public GameObject selectedClickedCardGobj;
    public float cardMoveDuration = 0.3f;
    public float _startX, _gapX, _fixedY;
    public int playerIndex;

    public bool isThisObjectClicked;
    public bool canPlay = false;
    public bool hasLead = false;


    private void Awake()
    {
        if (instance == null) instance = this;
    }

    private void Update()
    {
        CheckLeadCardPossession();

        if (Input.GetMouseButtonDown(0) && isThisObjectClicked)
        {
            TryPlaySelectedCard();
        }
    }

    private void CheckLeadCardPossession()
    {
        hasLead = false;
        foreach (var cardObj in cardsOnHand)
        {
            if (cardObj.GetComponent<CardSwipeController>().cardGroup == TrickManager.instance.leadCardGroup)
            {
                hasLead = true;
                break;
            }
        }
    }

    private void TryPlaySelectedCard()
    {
        if (selectedClickedCardGobj == null) return;

        var card = selectedClickedCardGobj.GetComponent<CardSwipeController>();
        GameManager.instance.selectedAndServedFisrtPlayer = selectedClickedCardGobj;
       
        if (!TrickManager.instance.IsLegalPlay(card, 0))
        {
            Debug.Log("Cannot play this card: must follow lead suit if possible.");
            return;
        }

       
        GameObject cloneVfx = Instantiate(clickVfx, transform.position, Quaternion.identity);
        Destroy(cloneVfx, 0.5f);

        ServeCard(card);
    }

    private void ServeCard(CardSwipeController card)
    {
        if (!canPlay) return;

        // serve card
        

        if (PlayerTurnSystem.instance.currentPlayerIndex != playerIndex)
            return;

        if (!TrickManager.instance.IsLegalPlay(card, playerIndex))
            return;

        if (!cardsOnHand.Contains(card.gameObject)) return;
        canPlay = false;
        cardsOnHand.Remove(card.gameObject);

        Transform target = GameManager.instance.boardMidPoints[playerIndex];
        Vector3 finalRotation = target.rotation.eulerAngles;


        card.transform.DOScale(Vector3.one * 0.5f, 0.15f).SetEase(Ease.OutSine);
        card.transform.DOMove(target.position, cardMoveDuration).SetEase(Ease.OutQuad);
        card.transform.DORotate(new Vector3(0, 0, 45), 0.25f).SetEase(Ease.OutQuad).OnComplete(() =>
        {

            card.transform.DOScale(Vector3.one * 0.75f, 0.15f).SetEase(Ease.OutSine);
            card.transform.DORotate(finalRotation, 0.25f).SetEase(Ease.InQuad).OnComplete(() =>
            {
                card.cardName = card.GetComponent<SpriteRenderer>().sprite.name;
                CardEvaluator.AssignCardGroupAndRank(card);
                CardEvaluator.EvaluateCardValue(card, "Player1", GameManager.instance.trumpCardGroup);
                TrickManager.instance.AddCardToTrick(card, 0);

                TrickManager.instance.isPlayerServedCard = true;
            });


        });
    }

    private IEnumerator WaitNextTurn()
    {
        PlayerTurnSystem.instance.turnIndicatorP1.SetActive(false);
        yield return new WaitForSeconds(0.5f);

        PlayerTurnSystem.instance.turnIndicatorP1.SetActive(false);
        PlayerTurnSystem.instance.turnCount++;

        if (PlayerTurnSystem.instance.turnCount >= 4)
        {
            PlayerTurnSystem.instance.turnCount = 0;
            PlayerTurnSystem.instance.SetTurn(TrickManager.instance.currentPlayerIndex);
        }
        else
        {
            PlayerTurnSystem.instance.NextTurnFunc();
        }
    }

    public void AddCard(GameObject card)
    {
        cardsOnHand.Add(card);
        RepositionCards();
    }

    public void RemoveCard(GameObject card)
    {
        if (cardsOnHand.Contains(card))
        {
            cardsOnHand.Remove(card);
            RepositionCards();
        }
    }

    public void RepositionCards()
    {
        cardsOnHand.Sort((a, b) =>
        {
            CardSwipeController ca = a.GetComponent<CardSwipeController>();
            CardSwipeController cb = b.GetComponent<CardSwipeController>();

            int groupCompare = ca.cardGroup.CompareTo(cb.cardGroup);
            if (groupCompare == 0) return ca.cardRank.CompareTo(cb.cardRank);
            return groupCompare;
        });

        for (int i = 0; i < cardsOnHand.Count; i++)
        {
            Vector3 targetPos = new Vector3(_startX + i * _gapX, _fixedY, 0);
            cardsOnHand[i].transform.DOMove(targetPos, cardMoveDuration);
        }
    }

    private void OnMouseEnter() => isThisObjectClicked = true;
    private void OnMouseExit() => isThisObjectClicked = false;
}

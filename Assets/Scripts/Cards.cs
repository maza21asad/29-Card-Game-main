using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Card" , menuName = "Scriptable/Card") ]
public class Cards : ScriptableObject
{
    public int totalCard;
    public int heartCard;

    public List<Sprite> allCardSprite;
    public List<Sprite> heartCardSprite;
    public List<Sprite> clubCardSprite;
    public List<Sprite> spadeCardSprite;

}

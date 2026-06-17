using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerTurn" , menuName = "Scriptable/TurnData")]
public class TurnData : ScriptableObject
{
    public int howManyPlayer;
    public string whichPlayerTurn; 

}

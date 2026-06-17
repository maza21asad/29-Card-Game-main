using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[Serializable]
public struct YourTeam_WinAndDefeatPosAndRot
{
    public List<Vector3> winPos;
    public List<Vector3> winRot;
    public List<Vector3> defeatPos;
    public List<Vector3> defeatRot;
   
    public int winExposerIndexAs_WinCount;
   
    public int defeatExposerIndexAs_DefeatCount;
    public bool isYourTeamWin, isYourTeamDefeat;
}


[Serializable]
public struct OpponentTeam_WinAndDefeatPosAndRot
{
    public List<Vector3> winPos;
    public List<Vector3> winRot;
    public List<Vector3> defeatPos;
    public List<Vector3> defeatRot;
   
    public int winExposerIndexAs_WinCount;
  
    public int defeatExposerIndexAs_DefeatCount;
    public bool isOpponentTeamWin, isOpponentTeamDefeat;
}


[CreateAssetMenu(fileName = "Scriptable", menuName = "Scriptable/WinOrDefeat")]

public class WhichTeamWinOrDefeat : ScriptableObject
{
    public YourTeam_WinAndDefeatPosAndRot yourTeam_winAndDefeat_PosAndRots;
    public OpponentTeam_WinAndDefeatPosAndRot opponentTeam_winAndDefeat_PosAndRots;

}

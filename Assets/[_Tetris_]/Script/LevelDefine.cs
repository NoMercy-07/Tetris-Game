using System.Collections.Generic;
using System.Numerics;
using UnityEngine;

[CreateAssetMenu(fileName = "LevelDatas", menuName = "Tetris/Level")]
public class LevelDefine : ScriptableObject
{
    public List<LevelDetails> LevelDetails = new List<LevelDetails>();
}

[System.Serializable]
public class LevelDetails
{
    public int Level;
    public int LevelValue;
    public bool IsLocked;
    public int CoinValue;
    public GameObject LevelPrefab;

    public LevelTargetType TargetType;
    public GameMode GameMode;

    [HideInInspector] public int LinesToDestroy;
    [HideInInspector] public int ScoreToReach;
    [HideInInspector] public int TimeLimit;
    [HideInInspector] public int MoveLimit;
}

public enum LevelTargetType
{
    LinesOnly,
    ScoreOnly,
    Both
}

public enum GameMode 
{
    TimeRush,
    Classic
}

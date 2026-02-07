using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum SkinType
{
    Avatar,
    BackgroundTheme,
    BlockTheme
}

[System.Serializable]
public class SkinDetails
{
    public string skinID;
    public SkinType skinType;
    public Sprite skin;
    public int cost;
    public int skinIndex;
    public bool isFree;
    public bool isPurchased;
    public bool isSelected;
}

[CreateAssetMenu(menuName = "Skin System/Skin Item")]
public class SkinData : ScriptableObject
{
    public List<SkinDetails> data;
}

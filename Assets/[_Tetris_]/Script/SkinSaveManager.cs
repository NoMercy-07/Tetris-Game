using System.Collections.Generic;
using UnityEngine;

public static class SkinSaveManager
{
    private const string SaveKey = "SkinSave_";

    public static void SaveSkinState(string skinID, bool purchased, bool selected)
    {
        PlayerPrefs.SetInt(SaveKey + skinID + "_p", purchased ? 1 : 0);
        PlayerPrefs.SetInt(SaveKey + skinID + "_s", selected ? 1 : 0);
        PlayerPrefs.Save();
    }

    public static void LoadSkinStates(List<SkinDetails> skins)
    {
        foreach (var skin in skins)
        {
            skin.isPurchased = PlayerPrefs.GetInt(SaveKey + skin.skinID + "_p", 0) == 1;
            skin.isSelected = PlayerPrefs.GetInt(SaveKey + skin.skinID + "_s", 0) == 1;

            switch (skin.skinType)
            {
                case SkinType.Avatar:
                    if (skin.isSelected)
                    {
                        UIManager.Instance.OnImageChange(skin.skin);
                    }
                    break;
                case SkinType.BackgroundTheme:
                    if (skin.isSelected)
                    {
                        SkinsManager.instance.currentBGIndex = skin.skinIndex;
                        UIManager.Instance.BGTheme.sprite = skin.skin;
                    }
                    break;
                case SkinType.BlockTheme:
                    if (skin.isSelected)
                    {
                        SkinsManager.instance.currentTileSkinIndex = skin.skinIndex;
                        UIManager.Instance.BlockTheme.sprite = skin.skin;
                    }
                    break;
            }
        }
    }

    public static void DeselectAll(List<SkinDetails> skins)
    {
        foreach (var skin in skins)
        {
            skin.isSelected = false;
            SaveSkinState(skin.skinID, skin.isPurchased, false);
        }
    }
}

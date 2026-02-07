using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

[System.Serializable]
public class TileSkin
{
    public string skinName;
    public Tile[] tiles;
    public Tile[] previewTiles;
}

[System.Serializable]
public class BackgroundSkin
{
    public string skinName;
    public Sprite backgroundSprite;
}


public class SkinsManager : MonoBehaviour
{
    public static SkinsManager instance;

    [Header("Tile Skins")]
    public List<TileSkin> tileSkins;
    public int currentTileSkinIndex = 0;

    [Header("Background Skins")]
    public List<BackgroundSkin> backgroundSkins;
    public int currentBGIndex = 0;
    public SpriteRenderer backgroundImage;

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject); 
    }

    public Tile[] GetCurrentTiles() => tileSkins[currentTileSkinIndex].tiles;

    public Tile[] GetCurrentPreviewTiles() => tileSkins[currentTileSkinIndex].previewTiles;

    public void SetTileSkin(int index)
    {
        if (index >= 0 && index < tileSkins.Count)
            currentTileSkinIndex = index;
    }
        
    public void SetBackgroundSkin(int index)
    {
        if (index >= 0 && index < backgroundSkins.Count)
        {
            currentBGIndex = index;
            backgroundImage.sprite = backgroundSkins[currentBGIndex].backgroundSprite;
        }
    }
}
 
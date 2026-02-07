using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SkinHandler : MonoBehaviour
{
    public static SkinHandler instance;

    [Space]
    [Header("Scriptables")]
    public SkinData AvatarskinData;
    public SkinData BackgroundskinData;
    public SkinData BlockskinData;

    [Space(10)]
    [Header("AvatarBlock")]
    public GameObject AV_Block_Prefab;
    public Transform AV_Block_Parent; 

    [Space(10)]
    [Header("BackgroundBlock")]
    public GameObject BG_Block_Prefab;
    public Transform BG_Block_Parent; 

    [Space(10)]
    [Header("BlockSkin")]
    public GameObject BS_Block_Prefab;
    public Transform BS_Block_Parent;

    public List<SkinItemUI> AvatarSkinUIs = new List<SkinItemUI>();
    public List<SkinItemUI> BackgroundSkinUIs = new List<SkinItemUI>();
    public List<SkinItemUI> BlockSkinUIs = new List<SkinItemUI>();


    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        SkinSaveManager.LoadSkinStates(AvatarskinData.data);
        SkinSaveManager.LoadSkinStates(BackgroundskinData.data);
        SkinSaveManager.LoadSkinStates(BlockskinData.data);

        EnsureDefaultSelected(AvatarskinData.data);
        EnsureDefaultSelected(BackgroundskinData.data);
        EnsureDefaultSelected(BlockskinData.data);

        BlockSpawner();
    }

    private void EnsureDefaultSelected(List<SkinDetails> list)
    {
        bool anySelected = list.Exists(s => s.isSelected);

        if (!anySelected && list.Count > 0)
        {
            list[0].isFree = true;
            list[0].isPurchased = true;
            list[0].isSelected = true;
            SkinSaveManager.SaveSkinState(list[0].skinID, true, true);

            switch (list[0].skinType)
            {
                case SkinType.Avatar:
                    if (list[0].isSelected)
                    {
                        UIManager.Instance.OnImageChange(list[0].skin);
                    }
                    break;
                case SkinType.BackgroundTheme:
                    if (list[0].isSelected)
                    {
                        SkinsManager.instance.currentBGIndex = list[0].skinIndex;
                        UIManager.Instance.BGTheme.sprite = list[0].skin;
                    }
                    break;
                case SkinType.BlockTheme:
                    if (list[0].isSelected)
                    {
                        SkinsManager.instance.currentTileSkinIndex = list[0].skinIndex;
                        UIManager.Instance.BlockTheme.sprite = list[0].skin;
                    }
                    break;
            }
        }
    }

    public void BlockSpawner()
    {
        ClearChildren(AV_Block_Parent);
        ClearChildren(BG_Block_Parent);
        ClearChildren(BS_Block_Parent);

        AvatarSkinUIs.Clear();
        BackgroundSkinUIs.Clear();
        BlockSkinUIs.Clear();

        foreach (var skin in AvatarskinData.data)
        {
            GameObject block = Instantiate(AV_Block_Prefab, AV_Block_Parent);
            SkinItemUI skinUI = block.GetComponent<SkinItemUI>();
            if (skinUI != null)
            {
                skinUI.InitializeUI(skin);
                AvatarSkinUIs.Add(skinUI);
            }
        }

        foreach (var skin in BackgroundskinData.data)
        {
            GameObject block = Instantiate(BG_Block_Prefab, BG_Block_Parent);
            SkinItemUI skinUI = block.GetComponent<SkinItemUI>();
            if (skinUI != null)
            {
                skinUI.InitializeUI(skin);
                BackgroundSkinUIs.Add(skinUI);
            }
        }

        foreach (var skin in BlockskinData.data)
        {
            GameObject block = Instantiate(BS_Block_Prefab, BS_Block_Parent);
            SkinItemUI skinUI = block.GetComponent<SkinItemUI>();
            if (skinUI != null)
            {
                skinUI.InitializeUI(skin);
                BlockSkinUIs.Add(skinUI);
            }
        }
    }


    private void ClearChildren(Transform parent)
    {
        foreach (Transform child in parent)
        {
            Destroy(child.gameObject);
        }
    }
}

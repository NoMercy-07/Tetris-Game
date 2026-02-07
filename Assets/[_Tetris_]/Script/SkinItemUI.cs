using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using DG.Tweening;

public class SkinItemUI : MonoBehaviour
{
    private SkinDetails OwnSkinDetails;

    [Header("Buttons")]
    public Button SelectionBTN;
    public Button BuyBTN;

    [Header("Status Texts")]
    public GameObject SelectedTXT;
    public GameObject FreeTXT;
    public GameObject PurchasedTXT;

    [Header("UI Elements")]
    public Image SkinIcon;
    public GameObject CoinUI;
    public TextMeshProUGUI AmountText;
    public Image Tick;

    private void Start()
    {
        BuyBTN.onClick.AddListener(OnBuy);
        SelectionBTN.onClick.AddListener(OnSelect);
    }

    public void InitializeUI(SkinDetails skinDetails)
    {
        OwnSkinDetails = skinDetails;

        if (SkinIcon != null && OwnSkinDetails.skin != null)
            SkinIcon.sprite = OwnSkinDetails.skin;

        bool isFree = OwnSkinDetails.isFree;
        bool isPurchased = OwnSkinDetails.isPurchased;
        bool isSelected = OwnSkinDetails.isSelected;

        Tick.gameObject.SetActive(isSelected);
        SelectionBTN.interactable = isFree || isPurchased;

        if (isFree)
        {
            SelectedTXT.SetActive(isSelected);
            FreeTXT.SetActive(!isSelected); // Only show if not selected
            PurchasedTXT.SetActive(false);
            CoinUI.SetActive(false);
            BuyBTN.gameObject.SetActive(false);
        }
        else
        {
            SelectedTXT.SetActive(isSelected);
            FreeTXT.SetActive(false);
            PurchasedTXT.SetActive(isPurchased && !isSelected);
            CoinUI.SetActive(!isPurchased);
            BuyBTN.gameObject.SetActive(!isPurchased);

            if (!isPurchased && AmountText != null)
                AmountText.text = OwnSkinDetails.cost.ToString();
        }
    }

    private void OnBuy()
    {
        AudioManager.instance.Play(SoundNames.Click);

        if (!OwnSkinDetails.isPurchased)
        {
            bool canBuy = CoinManager.Instance.SpendCoins(OwnSkinDetails.cost);

            if (canBuy)
            {
                OwnSkinDetails.isPurchased = true;

                // Auto-select the purchased skin
                List<SkinDetails> targetList = GetSkinListByType(OwnSkinDetails.skinType);
                SkinSaveManager.DeselectAll(targetList);
                OwnSkinDetails.isSelected = true;

                // Save the state with isPurchased = true, isSelected = true
                SkinSaveManager.SaveSkinState(OwnSkinDetails.skinID, true, true);

                // Apply the selection effect
                RefreshSameTypeSkinUIs(OwnSkinDetails.skinType);

                switch (OwnSkinDetails.skinType)
                {
                    case SkinType.Avatar:
                        UIManager.Instance.OnImageChange(OwnSkinDetails.skin);
                        break;
                    case SkinType.BackgroundTheme:
                        SkinsManager.instance.currentBGIndex = OwnSkinDetails.skinIndex;
                        UIManager.Instance.BGTheme.sprite = OwnSkinDetails.skin;
                        break;
                    case SkinType.BlockTheme:
                        SkinsManager.instance.currentTileSkinIndex = OwnSkinDetails.skinIndex; 
                        UIManager.Instance.BlockTheme.sprite = OwnSkinDetails.skin;
                        break;
                }

                // Update the current UI
                InitializeUI(OwnSkinDetails);
            }
            else
            {
                AudioManager.instance.Play(SoundNames.PopUp);
                UIManager.Instance.ShowPopup(UIPopup.OutOfCoin);
            }
        }
    }


    //private void OnBuy()
    //{
    //    AudioManager.instance.Play(SoundNames.Click);

    //    if (!OwnSkinDetails.isPurchased)
    //    {
    //        bool canBuy = CoinManager.Instance.SpendCoins(OwnSkinDetails.cost);

    //        if (canBuy)
    //        {
    //            OwnSkinDetails.isPurchased = true;
    //            SkinSaveManager.SaveSkinState(OwnSkinDetails.skinID, true, OwnSkinDetails.isSelected);
    //            InitializeUI(OwnSkinDetails);
    //        }
    //        else
    //        {
    //            AudioManager.instance.Play(SoundNames.PopUp);
    //            UIManager.Instance.ShowPopup(UIPopup.OutOfCoin);
    //        }
    //    }
    //}

    private void OnSelect()
    {
        AudioManager.instance.Play(SoundNames.Click);
        if (!OwnSkinDetails.isPurchased) return;

        List<SkinDetails> targetList = GetSkinListByType(OwnSkinDetails.skinType);
        SkinSaveManager.DeselectAll(targetList);

        OwnSkinDetails.isSelected = true;
        SkinSaveManager.SaveSkinState(OwnSkinDetails.skinID, true, true);

        // Refresh all UI blocks of the same type without respawning
        RefreshSameTypeSkinUIs(OwnSkinDetails.skinType);

        switch (OwnSkinDetails.skinType)
        {
            case SkinType.Avatar:
                if (OwnSkinDetails.isSelected)
                {
                    UIManager.Instance.OnImageChange(OwnSkinDetails.skin);
                }
                break;
            case SkinType.BackgroundTheme:
                if (OwnSkinDetails.isSelected)
                {
                    SkinsManager.instance.currentBGIndex = OwnSkinDetails.skinIndex;
                    UIManager.Instance.BGTheme.sprite = OwnSkinDetails.skin;
                }
                break;
            case SkinType.BlockTheme:
                if (OwnSkinDetails.isSelected)
                {
                    SkinsManager.instance.currentTileSkinIndex = OwnSkinDetails.skinIndex;
                    UIManager.Instance.BlockTheme.sprite = OwnSkinDetails.skin;
                }
                break;
        }
    }

    private void RefreshSameTypeSkinUIs(SkinType type)
    {
        List<SkinItemUI> uiList = GetUIListByType(type);
        foreach (var ui in uiList)
        {
            ui.InitializeUI(ui.OwnSkinDetails);
        }
    }

    private List<SkinItemUI> GetUIListByType(SkinType type)
    {
        switch (type)
        {
            case SkinType.Avatar: return SkinHandler.instance.AvatarSkinUIs;
            case SkinType.BackgroundTheme: return SkinHandler.instance.BackgroundSkinUIs;
            case SkinType.BlockTheme: return SkinHandler.instance.BlockSkinUIs;
            default: return null;
        }
    }

    private List<SkinDetails> GetSkinListByType(SkinType type)
    {
        switch (type)
        {
            case SkinType.Avatar: return SkinHandler.instance.AvatarskinData.data;
            case SkinType.BackgroundTheme: return SkinHandler.instance.BackgroundskinData.data;
            case SkinType.BlockTheme: return SkinHandler.instance.BlockskinData.data;
            default: return null;
        }
    }
}

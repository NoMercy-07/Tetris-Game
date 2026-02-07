using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;

[System.Serializable]
public class PanelData
{
    public UIPanel panelType;
    public GameObject panelObject;
}

[System.Serializable]
public class PopupData
{
    public UIPopup popupType;
    public GameObject popupObject;
}

public enum UIPanel
{
    HomePanel,
    MerathonSetting,
    TimeRushSetting,
    ClassicSetting,
    LevelSelections,
    GamePanelForLevls,
    GamePanelForMarathon,
    PausePanel,
    WinPanel,
    LosePanel,
    FortuneWheel,
    SettingPanel,
    StorePanel,
    ProfilePanel,
    ChangeAVPanel,
    ChangeBGTheme,
    ChangeBlockTheme
}

public enum UIPopup
{
    SettingsPopup,
    SpeedSelectionPopUp,
    WinPopUp,
    LosePopUp,
    LosePopUpForLevel,
    PausePopUp,
    FortunWheel,
    HowToPlay,
    QuitPopUp,
    OutOfCoin,
    None
}

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("CurrentActive")]
    public GameObject BlackBG;
    public UIPopup currentPopup;
    public Stack<UIPanel> panelHistory = new Stack<UIPanel>();
    public Stack<UIPopup> popupHistory = new Stack<UIPopup>();

    [Header("Panels")]
    public List<PanelData> panelDataList;
    private Dictionary<UIPanel, GameObject> panelDict;
    public GameObject currentPanel;

    [Header("Popups")]
    public List<PopupData> popupDataList;
    public Dictionary<UIPopup, GameObject> popupDict;

    [Header("UserData")]
    public TextMeshProUGUI U_Name;
    public TextMeshProUGUI U_NameProfile;
    public TMP_InputField U_NameRename;
    public Image PrForMain;
    public Image PrForLosePopUp;
    public Image PrForProfileScreen_1;
    public Image PrForProfileScreen_2;
    public Image PrForMainProfile;

    public Image BGTheme;
    public Image BlockTheme;

    private const string UsernameKey = "Username";
    public string CurrentUsername { get; private set; }

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        panelDict = new Dictionary<UIPanel, GameObject>();
        foreach (var data in panelDataList)
            panelDict[data.panelType] = data.panelObject;

        foreach (var panel in panelDict.Values)
            panel.SetActive(false);

        popupDict = new Dictionary<UIPopup, GameObject>();
        foreach (var data in popupDataList)
            popupDict[data.popupType] = data.popupObject;

        foreach (var popup in popupDict.Values)
            popup.SetActive(false);
    }

    private void Start()
    {
        ShowPanelNormally(UIPanel.HomePanel);
        if (PlayerPrefs.HasKey(UsernameKey))
        {
            CurrentUsername = PlayerPrefs.GetString(UsernameKey);
        }
        else
        {
            GenerateAndSaveGuestName();
        }

        U_Name.text = CurrentUsername;
        U_NameProfile.text = CurrentUsername;
        U_NameRename.text = CurrentUsername;
        BlackBG.SetActive(false);
    } 
    public void OnImageChange(Sprite toChange)
    {
        PrForMain.sprite = toChange;
        PrForLosePopUp.sprite = toChange;
        PrForProfileScreen_1.sprite = toChange;
        PrForProfileScreen_2.sprite = toChange;
        PrForMainProfile.sprite = toChange;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !GameTourManager.Instance.IsTutorial)
        {
            if (GameManager.Instance.IsGameOver &&
                (currentPopup == UIPopup.WinPopUp ||
                 currentPopup == UIPopup.LosePopUp ||
                 currentPopup == UIPopup.LosePopUpForLevel))
            {
                return;
            }

            if (currentPopup == UIPopup.PausePopUp)
            {
                GameManager.Instance.IsGamePause = false;
                HidePopup(currentPopup);
                return;
            }
            else if (GetPanelType(currentPanel) == UIPanel.GamePanelForLevls || GetPanelType(currentPanel) == UIPanel.GamePanelForMarathon)
            {
                ShowPopup(UIPopup.PausePopUp);
                AudioManager.instance.Play(SoundNames.PopUp);
                GameManager.Instance.IsGamePause = true;
                return;
            }

            if (popupHistory.Count > 0 &&
                currentPopup != UIPopup.WinPopUp &&
                currentPopup != UIPopup.LosePopUp &&
                currentPopup != UIPopup.LosePopUpForLevel)
            {
                var poppedPopup = popupHistory.Pop();
                Debug.LogWarning($"{popupHistory.Count} :: SystemBackPop {poppedPopup}");

                if (currentPopup == UIPopup.SettingsPopup)
                    TabSelectors.Instance.SelectTab(TabName.Home);

                HidePopup(currentPopup);
                return;
            }

            if (panelHistory.Count > 0 &&
                GetPanelType(currentPanel) != UIPanel.GamePanelForLevls &&
                GetPanelType(currentPanel) != UIPanel.GamePanelForMarathon)
            {
                var poppedPanel = panelHistory.Pop();
                Debug.LogWarning($"{panelHistory.Count} :: SystemBackPanel {poppedPanel}");

                switch (GetPanelType(currentPanel))
                {
                    case UIPanel.StorePanel:
                    case UIPanel.ProfilePanel:
                        TabSelectors.Instance.SelectTab(TabName.Home);
                        break;
                }

                var currentType = GetPanelType(currentPanel);

                if (currentType == UIPanel.ChangeAVPanel ||
                    currentType == UIPanel.ChangeBGTheme ||
                    currentType == UIPanel.ChangeBlockTheme)
                {
                    StartCoroutine(ShowPanel(UIPanel.ProfilePanel));
                }
                else if (currentType == UIPanel.ProfilePanel)
                {
                    panelHistory.Clear();
                    StartCoroutine(ShowPanel(UIPanel.HomePanel));
                }
                else
                {
                    StartCoroutine(ShowPanel(poppedPanel));
                }
            }  
            else
            {
                ShowPopup(UIPopup.QuitPopUp);
            }
        }
    }

    public void UpdateNamePreview(string typedName)
    {
        U_Name.text = typedName;
        U_NameProfile.text = typedName;
        U_NameRename.text = typedName;
    }

    public void FinalizeRename(string newName)
    {
        if (!string.IsNullOrWhiteSpace(newName))
        {
            RenameUser(newName);

            U_Name.text = CurrentUsername;
            U_NameProfile.text = CurrentUsername;
            U_NameRename.text = CurrentUsername;
        }
    }

    void LoadUsername()
    {
        if (PlayerPrefs.HasKey(UsernameKey))
        {
            CurrentUsername = PlayerPrefs.GetString(UsernameKey);
        }
        else
        {
            GenerateAndSaveGuestName();
        }

        Debug.Log("Loaded Username: " + CurrentUsername);
    }

    string GenerateAndSaveGuestName()
    {
        int randomNumber = Random.Range(1000, 9999);
        CurrentUsername = "GUEST_" + randomNumber;
        PlayerPrefs.SetString(UsernameKey, CurrentUsername);
        PlayerPrefs.Save();

        return CurrentUsername;
    }

    public void RenameUser(string newName)
    {
        if (!string.IsNullOrWhiteSpace(newName))
        {
            CurrentUsername = newName;
            PlayerPrefs.SetString(UsernameKey, newName);
            PlayerPrefs.Save();
            Debug.Log("Username renamed to: " + newName);
        }
    }

    public void OnManualBackPressed()
    {
        if (panelHistory.Count > 0)
        {
            UIPanel previousPanel = panelHistory.Pop();
            Debug.LogWarning(panelHistory.Count + " :: Manualy");
            StartCoroutine(ShowPanel(UIPanel.HomePanel));
        }
        else
        {
            Debug.LogWarning("No previous panel in history.");
        }
    }

    public IEnumerator ShowPanel(UIPanel panelType)
    {
        if (!panelDict.ContainsKey(panelType)) yield break;

        GameObject newPanel = panelDict[panelType];
        if (currentPanel == newPanel) yield break;

        if (currentPanel != null)
        {
            var currentPanelType = GetPanelType(currentPanel);
            if (currentPanelType != null && panelType != UIPanel.HomePanel)
            {
                panelHistory.Push(currentPanelType.Value);
            }
            HidePanel(currentPanel);
        }

        currentPanel = newPanel;
        newPanel.SetActive(true);
        AnimatePanelIn(newPanel);
    }

    public void ShowPanelNormally(UIPanel panelType)
    {
        if (!panelDict.ContainsKey(panelType)) return;

        GameObject newPanel = panelDict[panelType];
        if (currentPanel == newPanel) return;

        if (currentPanel != null)
        {
            var currentPanelType = GetPanelType(currentPanel);
            if (currentPanelType != null && panelType != UIPanel.HomePanel)
            {
                panelHistory.Push(currentPanelType.Value);
            }

            HidePanel(currentPanel);
        }

        currentPanel = newPanel;
        newPanel.SetActive(true);
    }

    public UIPanel? GetPanelType(GameObject panel)
    {
        foreach (var pair in panelDict)
        {
            if (pair.Value == panel)
                return pair.Key;
        }
        return null;
    }

    private void HidePanel(GameObject panel)
    {
        AnimatePanelOut(panel, () => panel.SetActive(false));
    }

    private Vector3 offScreenLeft = new Vector3(-2000f, 0, 0);
    private Vector3 offScreenRight = new Vector3(2000f, 0, 0);
    private Vector3 center = Vector3.zero;

    Sequence Panelseq;

    private void AnimatePanelIn(GameObject panel)
    {
        RectTransform rt = panel.GetComponent<RectTransform>();
        CanvasGroup cg = EnsureCanvasGroup(panel);

        rt.anchoredPosition = offScreenRight;
        cg.alpha = 0f;

        if (Panelseq != null && Panelseq.IsActive())
        {
            Panelseq.Kill();
            Panelseq = null;
        }

        Panelseq = DOTween.Sequence();
        Panelseq.Append(rt.DOAnchorPos(center, 0.2f).SetEase(Ease.OutCubic));
        Panelseq.Join(cg.DOFade(1f, 0.4f));
    }

    Sequence PanelseqHide;

    private void AnimatePanelOut(GameObject panel, System.Action onComplete)
    {
        RectTransform rt = panel.GetComponent<RectTransform>();
        CanvasGroup cg = EnsureCanvasGroup(panel);

        if (PanelseqHide != null && PanelseqHide.IsActive())
        {
            PanelseqHide.Kill();
            PanelseqHide = null;
        }

        PanelseqHide = DOTween.Sequence();
        PanelseqHide.Append(cg.DOFade(0f, 0.4f));
        PanelseqHide.Join(rt.DOAnchorPos(offScreenLeft, 0.2f).SetEase(Ease.InCubic));
        PanelseqHide.OnComplete(() => onComplete.Invoke());
    }

    Sequence PopUpOnseq;
    public void ShowPopup(UIPopup popupType)
    {
        if (!popupDict.TryGetValue(popupType, out GameObject popup)) return;   
        if (!GameTourManager.Instance.IsTutorialActive)
            BlackBG.SetActive(true);

        popup.SetActive(true);
        currentPopup = popupType;
        popupHistory.Push(popupType);

        RectTransform rt = popup.GetComponent<RectTransform>();
        CanvasGroup cg = EnsureCanvasGroup(popup);

        cg.alpha = 0f;
        rt.localScale = Vector3.zero;

        if (PopUpOnseq != null && PopUpOnseq.IsActive())
        {   
            PopUpOnseq.Kill();
            PopUpOnseq = null;
        }
           
        PopUpOnseq = DOTween.Sequence();
        PopUpOnseq.Append(rt.DOScale(1f, 0.4f).SetEase(Ease.OutBack));
        PopUpOnseq.Join(cg.DOFade(1f, 0.3f));
    }

    Sequence PopUpOffseq;
    public void HidePopup(UIPopup popupType)
    {
        if (!popupDict.TryGetValue(popupType, out GameObject popup)) return;
        currentPopup = UIPopup.None;

        if (popupType == UIPopup.HowToPlay)
            currentPopup = UIPopup.SettingsPopup;
        else
            BlackBG.SetActive(false);

        RectTransform rt = popup.GetComponent<RectTransform>();
        CanvasGroup cg = EnsureCanvasGroup(popup);

        if (PopUpOffseq != null && PopUpOffseq.IsActive())
        {
            PopUpOffseq.Kill();
            PopUpOffseq = null;
        }

        PopUpOffseq = DOTween.Sequence();
        PopUpOffseq.Append(cg.DOFade(0f, 0.2f));
        PopUpOffseq.Join(rt.DOScale(0f, 0.2f).SetEase(Ease.InBack));
        PopUpOffseq.OnComplete(() =>
        {
            popup.SetActive(false);
        });
    }

    public void HidePopupWithCallback(UIPopup popupType, System.Action callback)
    {
        if (!popupDict.TryGetValue(popupType, out GameObject popup)) return;

        RectTransform rt = popup.GetComponent<RectTransform>();
        CanvasGroup cg = EnsureCanvasGroup(popup);

        Sequence seq = DOTween.Sequence();
        seq.Append(cg.DOFade(0f, 0.2f));
        seq.Join(rt.DOScale(0f, 0.2f).SetEase(Ease.InBack));
        seq.OnComplete(() =>
        {
            popup.SetActive(false);
            callback?.Invoke();
        });
    }

    public void HideAllPopUps()
    {
        foreach (var popup in popupDict.Values)
        {
            BlackBG.SetActive(false);
            popup.SetActive(false);
            EnsureCanvasGroup(popup).alpha = 0f;
        }
    }

    public void HideALLPOP()
    {
        foreach (var popupData in popupDataList)
        {
            GameObject popup = popupData.popupObject;
            popup.SetActive(false);
        }
    }

    private CanvasGroup EnsureCanvasGroup(GameObject obj)
    {
        var cg = obj.GetComponent<CanvasGroup>();
        if (cg == null)
            cg = obj.AddComponent<CanvasGroup>();

        return cg;
    }
}

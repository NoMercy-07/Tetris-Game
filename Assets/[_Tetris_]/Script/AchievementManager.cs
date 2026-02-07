using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;
using DG.Tweening;

[System.Serializable]
public class Achievement
{
    public string achievementID;
    public TextMeshProUGUI textComponent;
    public GameObject tickObject;
    public bool isUnlocked;

    public void UpdateUI()
    {
        if (textComponent == null) Debug.LogWarning($"Missing textComponent for {achievementID}");
        if (tickObject == null) Debug.LogWarning($"Missing tickObject for {achievementID}");

        if (textComponent != null)
            textComponent.color = isUnlocked ? new Color(1f, 0.85f, 0f) : Color.white;

        if (tickObject != null)
            tickObject.SetActive(isUnlocked);
    }

}

public class AchievementManager : MonoBehaviour
{
    public static AchievementManager instance;

    public List<Achievement> allAchievements;

    public Button General;
    public Button Achievement;
    public Sprite Selected;
    public Sprite Unselect;

    public RectTransform panelGeneral;
    public RectTransform panelAchievements;

    public float animationDuration = 0.5f;

    private RectTransform currentPanel;

    public TextMeshProUGUI Totalline;
    public TextMeshProUGUI MerethonBest;
    public TextMeshProUGUI TimrushBest;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        currentPanel = panelGeneral;
        LoadAchievements();
        UpdateAllAchievementsUI();
        ShowGeneralData();
    }

    public void ShowGeneralData()
    {
        if (currentPanel == panelGeneral) return;

        panelAchievements.DOAnchorPos(new Vector2(1080, 0), animationDuration);
        panelGeneral.DOAnchorPos(Vector2.zero, animationDuration);
        currentPanel = panelGeneral;

        General.image.sprite = Selected;
        Achievement.image.sprite = Unselect;
    }

    public void ShowAchievements()
    {
        if (currentPanel == panelAchievements) return;

        panelGeneral.DOAnchorPos(new Vector2(-1080, 0), animationDuration);
        panelAchievements.DOAnchorPos(Vector2.zero, animationDuration);
        currentPanel = panelAchievements;

        General.image.sprite = Unselect;
        Achievement.image.sprite = Selected;
    }

    public void UnlockAchievement(string id)
    {
        Debug.Log("call for unlock " + id + " !!");

        foreach (var a in allAchievements)
        {
            if (a.achievementID == id)
            {
                if (a.isUnlocked)
                    return;

                a.isUnlocked = true;
                PlayerPrefs.SetInt("achievement_" + id, 1);
                a.UpdateUI();
                break;
            }
        }
    }

    private void LoadAchievements()
    {
        foreach (var a in allAchievements)
        {
            a.isUnlocked = PlayerPrefs.GetInt("achievement_" + a.achievementID, 0) == 1;
        }
    }

    [ContextMenu("Clear Achievements")]
    public void ClearAllAchievements()
    {
        foreach (var a in allAchievements)
        {
            PlayerPrefs.DeleteKey("achievement_" + a.achievementID);
            a.isUnlocked = false;
        }
        UpdateAllAchievementsUI();
    }

    public void UpdateAllAchievementsUI()
    {
        foreach (var a in allAchievements)
        {
            a.UpdateUI();
        }
    }
}
  
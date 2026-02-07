using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;

public enum TabName
{
    Home,
    Shop,
    Profile,
    Settings
}

[System.Serializable]
public class Tab
{
    public TabName name;                  // Enum Name
    public GameObject tabObject;          // UI Button holder
    public TextMeshProUGUI tabText;       // Tab label text
    public Image defaultIcon;             // Normal icon
    public Image selectedIcon;            // Selected icon
}

public class TabSelectors : MonoBehaviour
{
    public static TabSelectors Instance;

    public List<Tab> tabs;
    public float selectedScale = 1.2f;
    public float animationDuration = 0.2f;

    private TabName currentTab;

    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        foreach (var tab in tabs)
        {
            TabName thisTab = tab.name;
            tab.tabObject.GetComponent<Button>().onClick.AddListener(() => SelectTab(thisTab));
            tab.tabText.DOFade(0, 0);
        }

        SelectTab(TabName.Home, true);
    }


    public void SelectTab(TabName tabName, bool instant = false)
    {
        if (tabName == currentTab && !instant) return;
        currentTab = tabName;

        if (tabName != TabName.Settings || !instant)
            AudioManager.instance.Play(SoundNames.Click);

        foreach (var tab in tabs)
        {
            bool isSelected = tab.name == tabName;

            if (instant)
            {
                tab.defaultIcon.rectTransform.localScale = isSelected ? Vector3.one * selectedScale : Vector3.one;
                tab.defaultIcon.rectTransform.anchoredPosition = isSelected ? new Vector2(0, 32f) : Vector2.zero;

                tab.tabText.DOKill(); // <-- Important to stop any active fade
                tab.tabText.alpha = isSelected ? 1f : 0f;

                tab.selectedIcon.enabled = isSelected;
            }

            else
            {
                tab.defaultIcon.rectTransform.DOScale(isSelected ? selectedScale : 1f, animationDuration)
                    .SetEase(Ease.OutBack);

                Vector2 targetPos = isSelected ? new Vector2(0, 32f) : Vector2.zero;
                tab.defaultIcon.rectTransform.DOAnchorPos(targetPos, animationDuration)
                    .SetEase(Ease.OutBack);

                tab.tabText.DOFade(isSelected ? 1f : 0f, 0.15f);
                tab.selectedIcon.enabled = isSelected;
            }
        }
    }
}
  
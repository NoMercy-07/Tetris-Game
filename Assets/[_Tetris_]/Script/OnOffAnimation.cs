using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;

public class OnOffAnimation : MonoBehaviour
{
    public RectTransform handle;
    public TextMeshProUGUI toggleText;
    public Image background;

    [Header("Positions")]
    public Vector2 onHandlePosition;
    public Vector2 offHandlePosition;

    [Header("Colors")]
    public Color onColor = new Color(0.3f, 0.85f, 0.3f);
    public Color offColor = new Color(0.85f, 0.3f, 0.3f);

    [Header("Animation Settings")]
    public float moveDuration = 0.3f;

    private bool isOn = false;

    void Start()
    {
        Debug.Log(PlayerPrefs.GetString("IsOnOff" , null));
        SetState(isOn, true); // Set initial state instantly
    }

    public void Toggle()
    {
        isOn = !isOn;
        SetState(isOn, false);
    }

    void SetState(bool turnOn, bool instant)
    {
        Vector2 targetPos = turnOn ? onHandlePosition : offHandlePosition;
        Color targetColor = turnOn ? onColor : offColor;
        string targetText = turnOn ? "ON" : "OFF";

        PlayerPrefs.SetString("IsOnOff" , targetText);

        if (instant)
        {
            handle.anchoredPosition = targetPos;
            background.color = targetColor;
            toggleText.text = targetText;
        }
        else
        {
            handle.DOAnchorPos(targetPos, moveDuration).SetEase(Ease.OutQuad);
            background.DOColor(targetColor, moveDuration);
            toggleText.text = targetText;
            toggleText.transform.DOPunchScale(Vector3.one * 0.15f, 0.2f, 6, 1f);
        }
    }
}

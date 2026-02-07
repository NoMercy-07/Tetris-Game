using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class AnimatedSettingToggle : MonoBehaviour
{
    public enum ToggleType { Music, Sound, Vibration, GhostPiece }
    public ToggleType toggleType;

    [Header("UI References")]
    public RectTransform handle;

    [Header("Animation Settings")]
    public Vector2 onHandlePosition;
    public Vector2 offHandlePosition;
    public float moveDuration = 0.3f;

    [Header("Shadow Settings")]
    public bool useShadow = false;
    public Shadow shadowComponent;
    public Vector2 onShadowDistance = new Vector2(2f, -2f);
    public Vector2 offShadowDistance = new Vector2(0f, 0f);
    public float shadowTweenDuration = 0.3f;

    private bool isOn;

    void Start()
    {
        isOn = LoadToggleValue();
        SetToggleValueToGameManager(isOn);
        SetState(isOn, true);
    }

    public void Toggle()
    {
        isOn = !isOn;
        SaveToggleValue(isOn);
        SetToggleValueToGameManager(isOn);
        SetState(isOn, false);
    }

    void SetState(bool value, bool instant)
    {
        Vector2 targetPos = value ? onHandlePosition : offHandlePosition;

        switch (toggleType)
        {
            case ToggleType.Vibration:
                if (value) PermissionManager.instance.Vibrate();
                break;
            case ToggleType.Music:
                AudioManager.instance.bgSource.mute = !value;
                break;
            case ToggleType.Sound:
                AudioManager.instance.sfxSource.mute = !value;
                break;
        }

        if (instant)
        {
            handle.anchoredPosition = targetPos;
            if (useShadow && shadowComponent != null)
                shadowComponent.effectDistance = value ? onShadowDistance : offShadowDistance;
        }
        else
        {
            handle.DOAnchorPos(targetPos, moveDuration).SetEase(Ease.OutQuad);

            if (useShadow && shadowComponent != null)
            {
                DOTween.To(() => shadowComponent.effectDistance,
                           x => shadowComponent.effectDistance = x,
                           value ? onShadowDistance : offShadowDistance,
                           shadowTweenDuration)
                       .SetEase(Ease.OutQuad);
            }
        }
    }

    void SetToggleValueToGameManager(bool value)
    {
        if (GameManager.Instance == null) return;

        switch (toggleType)
        {
            case ToggleType.Music: GameManager.Instance.isMusicOn = value; break;
            case ToggleType.Sound: GameManager.Instance.isSoundOn = value; break;
            case ToggleType.Vibration: GameManager.Instance.isVibrationOn = value; break;
            case ToggleType.GhostPiece: GameManager.Instance.isGhostPieceOn = value; break;
        }
    }

    string GetPrefsKey() => "Toggle_" + toggleType.ToString();

    void SaveToggleValue(bool value)
    {
        PlayerPrefs.SetInt(GetPrefsKey(), value ? 1 : 0);
        PlayerPrefs.Save();
    }

    bool LoadToggleValue() => PlayerPrefs.GetInt(GetPrefsKey(), 1) == 1;
}

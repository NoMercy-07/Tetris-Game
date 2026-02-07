using UnityEngine;
using DG.Tweening;

public class UIButtonIdleAnim : MonoBehaviour
{
    public enum IdleAnimType { Pulse, Bob, Wiggle }

    public enum WiggleDirection
    {
        ZRotation,  // left-right shake
        YRotation,  // side to side flip
        XRotation,  // nodding
        Custom      // user-defined direction
    }

    [Header("Idle Animation Settings")]
    public IdleAnimType animationType = IdleAnimType.Pulse;
    public float animStrength = 0.1f;
    public float animDuration = 1f;
    public Ease animEase = Ease.InOutSine;
    public bool playOnStart = true;

    [Header("Wiggle Settings")]
    public WiggleDirection wiggleDirection = WiggleDirection.ZRotation;
    public Vector3 customWiggleAxis = new Vector3(0, 0, 1); // used only if WiggleDirection.Custom

    private RectTransform rectTransform;
    private Vector3 originalScale;
    private Vector3 originalPosition;
    private Quaternion originalRotation;
    private Sequence animSequence;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        originalScale = rectTransform.localScale;
        originalPosition = rectTransform.anchoredPosition;
        originalRotation = rectTransform.localRotation;
    }

    void Start()
    {
        if (playOnStart)
            PlayIdleAnimation();
    }

    public void PlayIdleAnimation()
    {
        animSequence?.Kill(true);

        switch (animationType)
        {
            case IdleAnimType.Pulse:
                animSequence = DOTween.Sequence()
                    .Append(rectTransform.DOScale(originalScale * (1f + animStrength), animDuration).SetEase(animEase))
                    .Append(rectTransform.DOScale(originalScale, animDuration).SetEase(animEase))
                    .SetLoops(-1);
                break;

            case IdleAnimType.Bob:
                animSequence = DOTween.Sequence()
                    .Append(rectTransform.DOScaleY(originalScale.y + animStrength, animDuration).SetEase(animEase))
                    .Append(rectTransform.DOScaleY(originalScale.y, animDuration).SetEase(animEase))
                    .SetLoops(-1);
                break;

            case IdleAnimType.Wiggle:
                Vector3 axis = GetWiggleAxis() * animStrength * 10f;

                animSequence = DOTween.Sequence()
                    .Append(rectTransform.DORotate(axis, animDuration).SetEase(animEase))
                    .Append(rectTransform.DORotate(Vector3.zero, animDuration).SetEase(animEase))
                    .SetLoops(-1);
                break;
        }
    }

    private Vector3 GetWiggleAxis()
    {
        switch (wiggleDirection)
        {
            case WiggleDirection.XRotation: return new Vector3(1, 0, 0);
            case WiggleDirection.YRotation: return new Vector3(0, 1, 0);
            case WiggleDirection.ZRotation: return new Vector3(0, 0, 1);
            case WiggleDirection.Custom: return customWiggleAxis.normalized;
            default: return Vector3.forward;
        }
    }

    public void StopIdleAnimation()
    {
        animSequence?.Kill(true);
        ResetToOriginalState();
    }

    public void PlayIdle() => PlayIdleAnimation();
    public void StopIdle() => StopIdleAnimation();

    private void ResetToOriginalState()
    {
        rectTransform.localScale = originalScale;
        rectTransform.anchoredPosition = originalPosition;
        rectTransform.localRotation = originalRotation;
    }
}

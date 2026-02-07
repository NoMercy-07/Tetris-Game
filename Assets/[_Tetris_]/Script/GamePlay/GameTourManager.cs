using DG.Tweening;
using GoogleMobileAds.Api;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Purchasing;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

public enum TuTMovementSteps
{
    LeftRight,
    Rotate,
    Hardrop,
    Done
}

public enum HandAnimType
{
    TapTap,
    SlideLeftRight,
    SlideDown
}


public class GameTourManager : MonoBehaviour
{
    public static GameTourManager Instance;

    [Header("Tutorial Canvas Elements")]
    public GameObject TutorialCanvas;
    public GameObject BlackBG;
    public bool IsTutorialActive = false;
    public bool NeedToChange = false;

    [Header("Original Mode Buttons")]
    public Transform ModeBTNContainer;
    public GameObject ClassicBTN;
    public GameObject TimeRushBTN;
    public GameObject MarathonBTN;

    [Header("New Game Buttons in Setting Panels")]
    public Transform NewGameContainer;
    public GameObject Classic_NewGameBTN;
    public GameObject TimeRush_NewGameBTN;
    public GameObject Marathon_NewGameBTN;

    [Header("Special Marathon Settings")]
    public GameObject SpeedPopupHand;
    public GameObject MarathonSettingsBTN;
    public GameObject SpeedSelectionPopup;

    [Header("GamePlay TuT")]
    public string Default;
    public string ToChange;
    public GameObject InviWall;
    public GameObject BoardSprite;
    public GameObject BoarderSprite;
    public GameObject Board;
    public GameObject Ghost;
    public bool IsTutorial = false;
    public bool IsGameTuT = false;
    public GameObject HandUI;
    public TextMeshProUGUI HandUIText;
    public Transform HandContainer;

    public bool IsHandAlreadyShown = false;

    public TuTMovementSteps CurrentStep;

    private GameObject currentClone;

    [Space(20)]
    [ReadOnlyInInspector] public string ClassicKey = "ClassicTour";
    [ReadOnlyInInspector] public string TimeRushKey = "TimeRushTour";
    [ReadOnlyInInspector] public string MerathonKey = "MerathonTour";
    [ReadOnlyInInspector] public string AllTutorial = "AllTutorialsDone";

    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        HandUI.SetActive(false);
        InviWall.SetActive(false);
        BlackBG.SetActive(false);
        StartTutorialIfNeeded();
    }

    public void StartTutorialIfNeeded()
    {
        CurrentStep = TuTMovementSteps.LeftRight;
        NeedToChange = true;

        if (PlayerPrefs.GetInt(ClassicKey, 0) == 0)  
            StartCoroutine(ShowTutorialForModeButton(ClassicBTN, ClassicKey));
        else if (PlayerPrefs.GetInt(TimeRushKey, 0) == 0)
            StartCoroutine(ShowTutorialForModeButton(TimeRushBTN, TimeRushKey));
        else if (PlayerPrefs.GetInt(MerathonKey, 0) == 0)
            StartCoroutine(ShowTutorialForModeButton(MarathonBTN, MerathonKey));
        else
        {   
            PlayerPrefs.SetInt("AllTutorialsDone", 1);
            AnimateAll(); 
            NeedToChange = false;
        }
    }

    public void AnimatorActions(GameObject AnimateThis)
    {
        ClassicBTN.GetComponent<UIButtonIdleAnim>().StopIdle();
        TimeRushBTN.GetComponent<UIButtonIdleAnim>().StopIdle();
        MarathonBTN.GetComponent<UIButtonIdleAnim>().StopIdle();

        AnimateThis.GetComponent<UIButtonIdleAnim>().PlayIdle();
    }

    void AnimateAll()
    {
        ClassicBTN.GetComponent<UIButtonIdleAnim>().PlayIdle();
        TimeRushBTN.GetComponent<UIButtonIdleAnim>().PlayIdle();
        MarathonBTN.GetComponent<UIButtonIdleAnim>().PlayIdle();
    }

    IEnumerator ShowTutorialForModeButton(GameObject originalBtn, string key)
    {
        InviWall.SetActive(true);
        IsTutorial = true;
        yield return new WaitForSeconds(0.5f);                                      

        AnimatorActions(originalBtn);
        BlackBG.SetActive(true);

        currentClone = Instantiate(originalBtn, ModeBTNContainer);
        currentClone.GetComponent<Button>().onClick.AddListener(() =>
        {
            ClearCaches();
            StartCoroutine(ShowNextStepAfterModeClick(key));
        });

        GameObject Temp = currentClone.transform.GetChild(1).gameObject;
        Temp.SetActive(true);

        PlayHandAnimation(HandAnimType.TapTap, Temp.transform.GetChild(0).gameObject);

        // Start from small and scale up
        Temp.transform.localScale = Vector3.zero;
        Temp.transform.DOScale(Vector3.one, 0.4f)
            .SetEase(Ease.OutBack);

        // Optional: Fade in message box (if using CanvasGroup)
        CanvasGroup group = Temp.GetComponent<CanvasGroup>();
        if (group != null)
        {
            group.alpha = 0f;
            group.DOFade(1f, 0.4f);
        }
    }

    IEnumerator ShowNextStepAfterModeClick(string key)
    {
        yield return new WaitForSeconds(0.75f);

        if (key == ClassicKey)
        {
            ShowTutorialForNewGameButton(Classic_NewGameBTN, key);
        }
        else if (key == TimeRushKey)
        {
            ShowTutorialForNewGameButton(TimeRush_NewGameBTN, key);
        }
        else if (key == MerathonKey)
        {
            StartCoroutine(ShowMarathonSpecialTutorial());
        }
    }

    IEnumerator ShowMarathonSpecialTutorial()
    {
        IsTutorialActive = true;
        // Step 1: Show tutorial for Settings Button
        yield return new WaitForSeconds(0.5f);
        BlackBG.SetActive(true);

        currentClone = Instantiate(MarathonSettingsBTN, NewGameContainer);

        currentClone.GetComponent<Button>().onClick.AddListener(() =>
        {
            ClearCaches();
            IsTutorialActive = true;
            StartCoroutine(ShowSpeedSelectPopupTutorial());
        });

        GameObject Temp = currentClone.transform.GetChild(0).gameObject;
        Temp.SetActive(true);

        PlayHandAnimation(HandAnimType.TapTap, Temp.transform.GetChild(0).gameObject);

        // Start from small and scale up
        Temp.transform.localScale = Vector3.zero;
        Temp.transform.DOScale(Vector3.one, 0.4f)
            .SetEase(Ease.OutBack);

        // Optional: Fade in message box (if using CanvasGroup)
        CanvasGroup group = Temp.GetComponent<CanvasGroup>();
        if (group != null)
        {
            group.alpha = 0f;
            group.DOFade(1f, 0.4f);
        }
    }

    IEnumerator ShowSpeedSelectPopupTutorial()
    {
        BlackBG.SetActive(true);
        yield return new WaitUntil(() => SpeedSelectionPopup.activeSelf);

        yield return new WaitForSeconds(0.5f);

        // Show the hand over the popup
        IsTutorialActive = false;
        if (SpeedPopupHand != null)
            SpeedPopupHand.SetActive(true);
    }


    public IEnumerator ShowMarathonNewGameButton()
    {
        yield return new WaitForSeconds(0.5f);
        ShowTutorialForNewGameButton(Marathon_NewGameBTN, MerathonKey);
    }

    void ShowTutorialForNewGameButton(GameObject originalBtn, string key)
    {
        BlackBG.SetActive(true);

        currentClone = Instantiate(originalBtn, NewGameContainer);

        currentClone.GetComponent<Button>().onClick.AddListener(() =>
        {
            StartCoroutine(GamePlayTutorial());
            ClearCaches();
            OnTutorialStepComplete(key);
        });

        GameObject Temp = currentClone.transform.GetChild(1).gameObject;
        Temp.SetActive(true);

        PlayHandAnimation(HandAnimType.TapTap, Temp.transform.GetChild(0).gameObject);

        // Start from small and scale up
        Temp.transform.localScale = Vector3.zero;
        Temp.transform.DOScale(Vector3.one, 0.4f)
            .SetEase(Ease.OutBack);

        // Optional: Fade in message box (if using CanvasGroup)
        CanvasGroup group = Temp.GetComponent<CanvasGroup>();
        if (group != null)
        {
            group.alpha = 0f;
            group.DOFade(1f, 0.4f);
        }
    }

    IEnumerator GamePlayTutorial()
    {
        IsGameTuT = true;
        GameManager.Instance._board.ActivePiece.softDropDistance = 10f;
        yield return new WaitForSeconds(0.5f);
        BlackBG.SetActive(true);
        SetToTutorialLayer();
    }

    public void GameTutBeingOff()
    {
        InviWall.SetActive(false);
        GameManager.Instance._board.ActivePiece.softDropDistance = 30f;
        IsTutorial = false;
        BlackBG.SetActive(false);
        SetToDefaultLayer();
        TurnOffHand();
    }

    public void SetToTutorialLayer()
    {
        SetSortingLayer(BoardSprite, ToChange);
        SetSortingLayer(BoarderSprite, ToChange);
        SetSortingLayerRecursive(Board, ToChange);
        SetSortingLayerRecursive(Ghost, ToChange);
    }

    public void SetToDefaultLayer()
    {
        SetSortingLayer(BoardSprite, Default);
        SetSortingLayer(BoarderSprite, Default);
        SetSortingLayerRecursive(Board, Default);
        SetSortingLayerRecursive(Ghost, Default);
    }

    private void SetSortingLayer(GameObject obj, string layerName)
    {
        if (obj != null)
        {
            SpriteRenderer sr = obj.GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                sr.sortingLayerName = layerName;
            }
        }
    }

    private void SetSortingLayerRecursive(GameObject obj, string layerName)
    {
        if (obj != null)
        {
            TilemapRenderer[] renderers = obj.GetComponentsInChildren<TilemapRenderer>(true);
            foreach (TilemapRenderer sr in renderers)
            {
                sr.sortingLayerName = layerName;
            }
        }
    }

    public void ShowTutorialUI(Piece piece)
    {
        if (HandUI == null || HandUIText == null || piece == null) return;

        IsHandAlreadyShown = true;

        // Set tutorial text
        switch (CurrentStep)
        {
            case TuTMovementSteps.LeftRight:
                HandUIText.text = "Tap and drag left or right to move the block.";
                break;
            case TuTMovementSteps.Rotate:
                HandUIText.text = "Tap the screen to spin the block.";
                break;
            case TuTMovementSteps.Hardrop:
                HandUIText.text = "Swipe down to drop the block instantly.";
                break;
        }

        // Calculate average position of block
        Vector3 avgPos = Vector3.zero;
        for (int i = 0; i < piece.Cells.Length; i++)
        {
            Vector3Int tilePos = piece.Cells[i] + piece.Position;
            avgPos += GameManager.Instance._board.Tilemap.CellToWorld(tilePos) + GameManager.Instance._board.Tilemap.cellSize / 2f;
        }
        avgPos /= piece.Cells.Length;

        // Offset based on step
        Vector3 offset = new Vector3(3f, -2.5f, 0);
        Vector3 loopOffset = Vector3.zero;

        switch (CurrentStep)
        {
            case TuTMovementSteps.LeftRight:
                loopOffset = Vector3.left * 60f;
                break;
            case TuTMovementSteps.Hardrop:
                loopOffset = Vector3.down * 60f;
                break;
        }

        Vector3 targetPos = avgPos + offset;

        // Animate appearance
        HandUI.SetActive(true);
        HandUI.transform.DOKill(); // Kill previous animations
        HandUI.transform.position = targetPos;
        HandUI.transform.localScale = Vector3.zero;

        // Smooth scale in
        HandUI.transform.DOScale(Vector3.one, 0.4f).SetEase(Ease.OutBack);

        // Animate the hand
        Transform hand = HandUI.transform.GetChild(0); // Get Hand GameObject
        hand.DOKill();

        if (CurrentStep == TuTMovementSteps.Rotate)
        {
            hand.localScale = Vector3.one;
            hand.DOScale(Vector3.one * 0.8f, 0.4f)
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo);
        }
        else
        {
            hand.localPosition = Vector3.zero;
            hand.DOLocalMove(loopOffset, 0.6f)
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo);
        }

        // Optional fade-in
        CanvasGroup group = HandUI.GetComponent<CanvasGroup>();
        if (group != null)
        {
            group.alpha = 0f;
            group.DOFade(1f, 0.4f);
        }
    }



    public void PlayHandAnimation(HandAnimType type, GameObject Hand)
    {
        if (Hand == null) return;

        Hand.transform.DOKill(); // Kill any existing animation
        Hand.transform.localScale = Vector3.one;

        switch (type)
        {
            case HandAnimType.TapTap:
                Vector3 minScale = Vector3.one * 0.8f;
                Vector3 maxScale = Vector3.one;

                Hand.transform.localScale = maxScale;
                Hand.transform.DOScale(minScale, 0.4f) // smoother and slower
                    .SetEase(Ease.InOutSine)
                    .SetLoops(-1, LoopType.Yoyo);
                break;

            case HandAnimType.SlideLeftRight:
                {
                    Vector3 originalPos = Hand.transform.position;  // use Hand's actual position
                    float offset = 100f;

                    Hand.transform.DOMoveX(originalPos.x + offset, 0.5f)
                        .SetEase(Ease.InOutSine)
                        .SetLoops(-1, LoopType.Yoyo); // no OnComplete needed for infinite loops
                    break;
                }


            case HandAnimType.SlideDown:
                Vector3 downOriginal = Hand.transform.position;
                float downOffset = 120f;

                Hand.transform.DOMoveY(downOriginal.y - downOffset, 0.5f).SetEase(Ease.InOutSine)
                    .SetLoops(2, LoopType.Yoyo)
                    .OnComplete(() => Hand.transform.position = downOriginal);
                break;
        }
    }

    public void TurnOffHand()
    {
        // Start from small and scale up
        HandUI.transform.localScale = Vector3.zero;
        HandUI.transform.DOScale(Vector3.zero, 0.4f)
            .SetEase(Ease.OutBack);

        // Optional: Fade in message box (if using CanvasGroup)
        CanvasGroup group = HandUI.GetComponent<CanvasGroup>();
        if (group != null)
        {
            group.alpha = 0f;
            group.DOFade(1f, 0.4f);
        }
    }

    public void OnTutorialStepComplete(string key)
    {
        PlayerPrefs.SetInt(key, 1);
        PlayerPrefs.Save();

        BlackBG.SetActive(false);
        if (currentClone != null) Destroy(currentClone);

        AnimateAll();
        NeedToChange = false;
    }

    public void ClearCaches()
    {
        BlackBG.SetActive(false);
        if (currentClone != null) Destroy(currentClone);
    }
}

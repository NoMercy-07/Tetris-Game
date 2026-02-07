using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Events;
using UnityEditor;
using System;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;

public class WheelManager : MonoBehaviour
{
    public List<WheelItem> wheelItems;

    public enum ITEM_TYPES
    {
        None = 0,
        x100 = 100,
        x200 = 200,
        x300 = 300,
        x400 = 400,
        x500 = 500,
        x600 = 600,
        x700 = 700,
        x800 = 800,

        TwoSteps = 2
    }

    public enum SPIN_DIRECTION
    {
        Clockwise,
        CounterClockwise
    }

    public SPIN_DIRECTION spinDirection;
    public List<AnimationCurve> spinCurves;


    [Range(1f, 10f)]
    [Tooltip("The chance of this item being selected (1% to 99%)")]
    public int minSpinTime = 3, maxSpinTime = 4;

    public List<Sprite> itemSprites;
    public UnityEvent onReward;
    public GameObject rewardEffectPrefab;

    public float rewardScale = 2f;

    public AnimationCurve rewardCurve;
    public AnimationCurve rewardScaleCurve;

    public WheelItem winItem;
    private GameObject rewardDisplay;

    public GameObject SpinBTN;
    public GameObject CloseBTN;
    public Transform CoinChip;

    private void OnEnable()
    {
        SpinBTN.transform.DOScale(1, 0.25f).SetEase(Ease.OutBack);
        CloseBTN.SetActive(true);
    }

    /// <summary>
    /// This code is for multiple spins at a time just call this function with values how many time you want to simulate eg. "SimulateTheWheel(1000);"
    /// </summary>
    /// <param name="wheelResults"></param>

    /* 
    public void SimulateTheWheel(int numberOfSpins)
    {
        Dictionary<ITEM_TYPES, int> dropResults = new Dictionary<ITEM_TYPES, int>();

        foreach (ITEM_TYPES item in Enum.GetValues(typeof(ITEM_TYPES)))
        {
            if (item != ITEM_TYPES.None)
                dropResults[item] = 0;
        }

        for (int i = 0; i < numberOfSpins; i++)
        {
            ITEM_TYPES wonItem = PickWinningItem();
            if (dropResults.ContainsKey(wonItem))
            {
                dropResults[wonItem]++;
            }
        }

        string output = "";
        foreach (var entry in dropResults)
        {
            output += $"Found {entry.Key} {entry.Value} time(s).\n";
        }

        Debug.Log($"Results from {numberOfSpins} spins:\n{output}");
    }
    public ITEM_TYPES PickWinningItem()
    {
        float weightedSum = 0f;

        foreach (var item in wheelItems)
        {
            weightedSum += item.dropChance;
        }

        float selectedItem = UnityEngine.Random.Range(0, weightedSum);

        foreach (var item in wheelItems)
        {
            selectedItem -= item.dropChance;
            if (selectedItem <= 0)
            {
                return item.itemType; // Return the selected item type
            }
        }

        return ITEM_TYPES.None; // Default return (should never reach here)
    }
    */

    public void PickWinningItem(WheelResults wheelResults = null)
    {
        float weightedSum = 0f;
        for (int i = 0; i <= wheelItems.Count - 1; i++)
        {
            weightedSum += wheelItems[i].dropChance;
        }
        float selectedItem = UnityEngine.Random.Range(0, weightedSum);
        for (int j = 0; j <= wheelItems.Count - 1; j++)
        {
            selectedItem -= wheelItems[j].dropChance;
            if (selectedItem <= 0 || j == wheelItems.Count - 1)
            {
                winItem = wheelItems[j];
                if (wheelResults != null)
                {
                    wheelResults.itemsWon.Add(wheelItems[j]);
                }
                break;
            }
        }
    }

    public void SpinTheWheel()
    {
        PickWinningItem();
        StartCoroutine(AnimateSpin(UnityEngine.Random.Range(minSpinTime, maxSpinTime), winItem));
        GameManager.Instance.OnSpinWheelUsed();
        SpinBTN.SetActive(false);
        CloseBTN.SetActive(false);
    }

    public void DayViseSpinWheel()
    {
        winItem = wheelItems[GameManager.Instance.CurrentSpinDay - 1];
        StartCoroutine(AnimateSpin(UnityEngine.Random.Range(minSpinTime, maxSpinTime), winItem));
        GameManager.Instance.OnSpinWheelUsed();
        SpinBTN.SetActive(false);
        CloseBTN.SetActive(false);
    }

    IEnumerator AnimateSpin(float spinTime, WheelItem winningItem)
    {
        Debug.Log("Winning item: " + winningItem.itemType.ToString() + winningItem.prefix + winningItem.itemValue + winningItem.affix +
                  "\nTarget angle: " + winningItem.itemObject.transform.localEulerAngles.z);

        AnimationCurve randomSpinCurve;
        if (spinCurves.Count == 0)
        {
            Debug.LogWarning("No spin animation curves defined! Creating and using an example curve...");
            spinCurves.Add(CreateSampleAnimation());
        }
        randomSpinCurve = spinCurves[UnityEngine.Random.Range(0, spinCurves.Count)];

        float spinTimer = 0f;
        Transform childToSpin = transform.GetChild(0);
        float startAngle = -(360 / wheelItems.Count);
        float spinMagnitude = 360;

        if (spinDirection == SPIN_DIRECTION.CounterClockwise)
        {
            spinMagnitude *= -1;
        }

        float landingAngle = (spinMagnitude * spinTime) + winningItem.itemObject.transform.localEulerAngles.z - ((360 / wheelItems.Count / 2) * 2);

        while (spinTimer < spinTime)
        {
            float newRotation;
            newRotation = landingAngle * -randomSpinCurve.Evaluate(spinTimer / spinTime);
            childToSpin.localEulerAngles = new Vector3(0, 0, newRotation + startAngle);
            spinTimer += Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }

        yield return new WaitForSeconds(1);

        if (winningItem.itemType == ITEM_TYPES.TwoSteps)
        {
            int currentIndex = wheelItems.IndexOf(winningItem);
            int twoStepsAheadIndex = 0;

            if (spinDirection == SPIN_DIRECTION.CounterClockwise)
            {
                twoStepsAheadIndex = (currentIndex - 2) % wheelItems.Count;
            }
            else
            {
                twoStepsAheadIndex = (currentIndex + 2) % wheelItems.Count;
            }

            winItem = null;
            winItem = wheelItems[twoStepsAheadIndex];
            Debug.Log("TwoSteps activated! New winning item: " + winItem.itemType);
            StartCoroutine(SmoothMoveToReward(winItem));
        }
        else
        {
            onReward.Invoke();
        }
    }

    IEnumerator SmoothMoveToReward(WheelItem newWinningItem)
    {
        Transform childToSpin = transform.GetChild(0);
        float currentAngle = childToSpin.localEulerAngles.z;
        float targetAngle = newWinningItem.itemObject.transform.localEulerAngles.z;
        float duration = 0.5f;

        float elapsedTime = 0f;
        while (elapsedTime < duration)
        {
            float newRotation = Mathf.LerpAngle(currentAngle, targetAngle, elapsedTime / duration);
            childToSpin.localEulerAngles = new Vector3(0, 0, newRotation);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        childToSpin.localEulerAngles = new Vector3(0, 0, targetAngle);

        yield return new WaitForSeconds(0.5f);
        onReward.Invoke();
    }

    public AnimationCurve CreateSampleAnimation()
    {
        Keyframe[] sampleKeyframes = new Keyframe[2];
        sampleKeyframes[0] = new Keyframe(0, 0);
        sampleKeyframes[1] = new Keyframe(1, 1);
        AnimationCurve sampleCurve = new AnimationCurve(sampleKeyframes);
        return sampleCurve;
    }

    public void StartReward()
    {
        StartCoroutine(AnimateReward(winItem));
    }

    IEnumerator AnimateReward(WheelItem winningItem)
    {
        Debug.Log("Reward item: " + winningItem.itemType.ToString() + winningItem.prefix + winningItem.itemValue + winningItem.affix +
                  "\nTarget angle: " + winningItem.itemObject.transform.localEulerAngles.z);

        float animationTimer = 0f;
        float animationTime = 1f;

        for (int i = 0; i <= transform.childCount - 1; i++)
        {
            //transform.GetChild(i).gameObject.SetActive(false);
        }

        rewardDisplay = Instantiate(winningItem.itemObject);
        rewardDisplay.transform.SetParent(gameObject.transform);
        rewardDisplay.transform.localPosition = Vector3.zero;
        rewardDisplay.transform.localEulerAngles = Vector3.zero;
        rewardDisplay.transform.localScale = Vector3.one;

        GameObject rewardSprite = rewardDisplay.transform.GetChild(0).gameObject;

        TextMeshProUGUI temp = rewardSprite.transform.GetChild(0).GetComponent<TextMeshProUGUI>();
        temp.text = winningItem.prefix + winningItem.itemValue + " " + winningItem.affix;

        Vector3 startPosition = rewardSprite.transform.localPosition;
        Vector3 startScale = rewardSprite.transform.localScale;

        Destroy(rewardSprite, 1.5f);

        if (rewardCurve == null)        
        {
            Debug.Log("Creating an example curve to use for the reward...");
            rewardCurve = CreateSampleAnimation();
        }

        if (rewardCurve == null)
        {
            Debug.Log("Creating an example curve to use for the reward scale...");
            rewardScaleCurve = CreateSampleAnimation();
        }

        while (animationTimer < animationTime && rewardDisplay != null)
        {   
            rewardSprite.transform.localPosition = new Vector3(0, startPosition.y * rewardCurve.Evaluate(animationTimer / animationTime), 0);
            rewardSprite.transform.localScale = new Vector3(   startScale.x + (rewardScale * rewardScaleCurve.Evaluate(animationTimer / animationTime)), startScale.y + (rewardScale * rewardScaleCurve.Evaluate(animationTimer / animationTime)), startScale.z + (rewardScale * rewardScaleCurve.Evaluate(animationTimer / animationTime)));
            animationTimer += Time.deltaTime;
            yield return new WaitForEndOfFrame();
        }

        if (rewardEffectPrefab != null && rewardDisplay != null)
        {
            GameObject rewardEffect = Instantiate(rewardEffectPrefab);
            rewardEffect.transform.SetParent(this.transform);
        }

        CoinManager.Instance.targetPosition = CoinChip.position;
        CoinManager.Instance.AddCoinsAnimated(rewardSprite.transform.position, winningItem.itemValue);

        yield return new WaitForSeconds(2f);
        UIManager.Instance.HidePopup(UIPopup.FortunWheel);
    }
}


[System.Serializable]
public class WheelItem
{
    public GameObject itemObject;
    [Range(1f, 99f)]
    [Tooltip("The chance of this item being selected (1% to 99%)")]
    public float dropChance = 1f;
    public Sprite itemSprite;
    public WheelManager.ITEM_TYPES itemType;
    public int itemValue = 1;
    public string prefix = "x";
    public string affix;
}


public class WheelResults
{
    public string output;
    public List<WheelItem> itemsWon = new List<WheelItem>();
}
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SensitivitySliderUI : MonoBehaviour
{
    public static SensitivitySliderUI Instance;

    [Header("UI Elements")]
    public Slider sensitivitySlider;
    public TextMeshProUGUI sensitivityLabel;
    public Button plusButton;
    public Button minusButton;

    [Header("Settings")]
    public float minValue;
    public float maxValue;
    public float stepSize;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        float savedValue = PlayerPrefs.GetFloat("SwipeSensitivity", 100f);
        sensitivitySlider.minValue = minValue;
        sensitivitySlider.maxValue = maxValue;
        sensitivitySlider.value = Mathf.InverseLerp(maxValue, minValue, savedValue) * (maxValue - minValue) + minValue;

        UpdateSensitivity(sensitivitySlider.value);

        sensitivitySlider.onValueChanged.AddListener(UpdateSensitivity);
        plusButton.onClick.AddListener(IncreaseSlider);
        minusButton.onClick.AddListener(DecreaseSlider);
    }


    public void UpdateSensitivity(float sliderValue)
    {
        float t = Mathf.InverseLerp(sensitivitySlider.minValue, sensitivitySlider.maxValue, sliderValue);  
        float delayValue = Mathf.Lerp(maxValue, minValue, t);

        GameManager.Instance.leftRightSensitivity = delayValue;
        PlayerPrefs.SetFloat("SwipeSensitivity", delayValue);
        PlayerPrefs.Save();        

        sensitivityLabel.text = Mathf.RoundToInt(sliderValue).ToString();
    }

    void IncreaseSlider()
    {
        float newValue = Mathf.Clamp(sensitivitySlider.value + stepSize, sensitivitySlider.minValue, sensitivitySlider.maxValue);
        sensitivitySlider.value = newValue;
        UpdateSensitivity(newValue);
    }

    void DecreaseSlider()
    {
        float newValue = Mathf.Clamp(sensitivitySlider.value - stepSize, sensitivitySlider.minValue, sensitivitySlider.maxValue);
        sensitivitySlider.value = newValue;
        UpdateSensitivity(newValue);       
    }
}

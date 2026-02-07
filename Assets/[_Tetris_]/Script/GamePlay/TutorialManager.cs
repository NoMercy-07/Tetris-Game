using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class TutorialManager : MonoBehaviour
{
    public static TutorialManager Instance;

    [Header("Tutorial Canvas Elements")]
    public GameObject TutorialCanvas;
    public GameObject BlackBG;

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

    [Header("Marathon Extras")]
    public GameObject Marathon_SettingBTN;
    public GameObject Marathon_SettingPanel; // The panel that opens when user clicks the settings

    private GameObject currentClone;
    private bool waitingForMarathonSettingClose = false;

    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        StartTutorialIfNeeded();
    }

    void StartTutorialIfNeeded()
    {
        if (PlayerPrefs.GetInt("ClassicTutDone", 0) == 0)
            ShowTutorialForButton(ClassicBTN, "ClassicTutDone");
        else if (PlayerPrefs.GetInt("TimeRushTutDone", 0) == 0)
            ShowTutorialForButton(TimeRushBTN, "TimeRushTutDone");
        else if (PlayerPrefs.GetInt("MarathonTutDone", 0) == 0)
            ShowTutorialForButton(MarathonBTN, "MarathonTutDone");
    }

    void ShowTutorialForButton(GameObject originalBtn, string key)
    {
        TutorialCanvas.SetActive(true);
        BlackBG.SetActive(true);

        currentClone = Instantiate(originalBtn, ModeBTNContainer);
        currentClone.GetComponent<Button>().onClick.RemoveAllListeners();
  
        currentClone.GetComponent<Button>().onClick.AddListener(() =>
        {
            OnTutorialStepComplete(key);
            originalBtn.GetComponent<Button>().onClick.Invoke(); // Forward original

            StartCoroutine(ShowNextStepAfterModeClick(key));
        });

        currentClone.transform.GetChild(1).gameObject.SetActive(true);
    }

    IEnumerator ShowNextStepAfterModeClick(string key)
    {
        yield return new WaitForSeconds(1f);

        if (key == "ClassicTutDone" && PlayerPrefs.GetInt("Classic_NewGameTutDone", 0) == 0)
        {
            ShowTutorialForNewGameButton(Classic_NewGameBTN, "Classic_NewGameTutDone");
        }
        else if (key == "TimeRushTutDone" && PlayerPrefs.GetInt("TimeRush_NewGameTutDone", 0) == 0)
        {
            ShowTutorialForNewGameButton(TimeRush_NewGameBTN, "TimeRush_NewGameTutDone");
        }
        else if (key == "MarathonTutDone" && PlayerPrefs.GetInt("Marathon_SettingTutDone", 0) == 0)
        {
            ShowTutorialForNewGameButton(Marathon_SettingBTN, "Marathon_SettingTutDone");

            // After setting tut done, wait for panel to be closed to show New Game
            waitingForMarathonSettingClose = true;
        }
        else if (PlayerPrefs.GetInt("Marathon_NewGameTutDone", 0) == 0)
        {
            ShowTutorialForNewGameButton(Marathon_NewGameBTN, "Marathon_NewGameTutDone");
        }
    }

    public void OnMarathonSettingClosed()
    {
        // Call this method when user closes Marathon setting panel
        if (waitingForMarathonSettingClose && PlayerPrefs.GetInt("Marathon_NewGameTutDone", 0) == 0)
        {
            waitingForMarathonSettingClose = false;
            ShowTutorialForNewGameButton(Marathon_NewGameBTN, "Marathon_NewGameTutDone");
        }
    }

    void ShowTutorialForNewGameButton(GameObject originalBtn, string key)
    {
        TutorialCanvas.SetActive(true);
        BlackBG.SetActive(true);

        currentClone = Instantiate(originalBtn, NewGameContainer);
        currentClone.GetComponent<Button>().onClick.RemoveAllListeners();

        currentClone.GetComponent<Button>().onClick.AddListener(() =>
        {
            OnTutorialStepComplete(key);
            originalBtn.GetComponent<Button>().onClick.Invoke(); // Forward original
        });

        currentClone.transform.GetChild(1).gameObject.SetActive(true); // glow
    }

    public void OnTutorialStepComplete(string key)
    {
        PlayerPrefs.SetInt(key, 1);
        PlayerPrefs.Save();

        if (currentClone != null) Destroy(currentClone);

        TutorialCanvas.SetActive(false);
    }
}

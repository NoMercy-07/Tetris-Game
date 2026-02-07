using GoogleMobileAds.Api;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

public enum Speed
{
    Slow = 1,
    Medium = 5,
    Fast = 10,
    VeryFast = 15
}

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    // ----------- ResourceManagements -----------
    [Header("ResourceManagements")]
    [Space(2)]
    [SerializeField] Button[] SpeedSelectButton;
    [SerializeField] Sprite Selected;
    [SerializeField] Sprite Unselected;

    // ----------- Level / Mode Related -----------
    [Header("Level Mode Setup")]
    [SerializeField] GameObject Game;
    [SerializeField] Transform BoardTilemap;
    [SerializeField] GameObject MarathonTilemap;
    public Board _board;
    public Ghost _ghost;

    public Tilemap Map;
    private GameObject currentTilemapObj;

    // ----------- Board Configuration -----------
    [Header("Board Configuration")]
    [Space(2)]
    public SpriteRenderer BoardSprite;
    public SpriteRenderer BoardBorder;
    public Vector3Int SpawnPosition;
    public Vector2Int BoardSize = new Vector2Int(10, 20);

    // ----------- Game Mechanics & Timers -----------
    [Header("Core Mechanics")]
    [Space(2)]
    public int HoldLimit = 3;
    public int NextPieceCount = 3;
    public float StepDelay = 1f;
    public float LockDelay = 0.5f;

    // ----------- Gameplay & UI Elements -----------
    [Header("Gameplay & UI")]
    [Space(2)]
    public int LineDestroyScore = 50;
    public int MultipleScore = 0;
    public bool IsGameOver = false;
    public bool IsGamePause = false;

    // ----------- Player Progress & Settings Keys -----------
    [Header("Progress & Settings Keys")]
    [Space(2)]
    private const string SensitivityKey = "TouchSensitivity";

    // ----------- Event Callbacks -----------
    public event Action<float> OnSensitivityChanged;


    // ----------- Gameplay Settings & Preferences -----------
    [Header("Player Preferences")]
    [Space(2)]
    public Speed selectedSpeed = Speed.Slow;
    public float leftRightSensitivity;

    public bool isMusicOn = true;
    public bool isSoundOn = true;
    public bool isVibrationOn = true;
    public bool isGhostPieceOn = true;


    // ----------- ResourceManagements -----------
    [Header("ResourceManagements")]
    [Space(2)]
    public int MerathonHighestScore;
    public int TotalLineCleared;
    public int TimerushBestScore;
    public int ClassicBestScore;


    // ----------- FortuneWheel -----------
    [Header("FortuneWheel")]
    [Space(2)]
    private const string LastSpinTimeKey = "LastSpinTime";
    private const string SpinDayCountKey = "SpinDayCount";
    public int CurrentSpinDay { get; private set; } = 1;


    [Space(10)]
    public int TotalCoinOfPhase = 0;


    private void Awake()
    {
        Instance = this;
        Application.targetFrameRate = 120;

        Game.SetActive(false);

        InitBoardSize();
        InitializeBlocks();

        isMusicOn = PlayerPrefs.GetInt("Toggle_Music", 1) == 1;
        isSoundOn = PlayerPrefs.GetInt("Toggle_Sound", 1) == 1;
        isVibrationOn = PlayerPrefs.GetInt("Toggle_Vibration", 1) == 1;
        isGhostPieceOn = PlayerPrefs.GetInt("Toggle_GhostPiece", 1) == 1;
    }

    private void Start()
    {
        LoadStats();
        LoadSettings();

        BoardSprite.size = BoardSize;

        Invoke(nameof(SpinWheelActivation), 1f);

        SetStepDelay(selectedSpeed);
        SpeedSelectorFun(0);

        TabSelectors.Instance.SelectTab(TabName.Home);
    }

    public void SpeedSelectorFun(int Index)
    {
        for (int i = 0; i < SpeedSelectButton.Length; i++)
        {
            SpeedSelectButton[i].image.sprite = Unselected;
        }

        SpeedSelectButton[Index].image.sprite = Selected;
    }

    public TetrisType selectedType;
    public TetrisBlockData[] tetrisBlockData_;
    private void InitBoardSize()
    {
        switch (selectedType)
        {
            case TetrisType.Tetromino:
                BoardSize = new Vector2Int(10, 20);
                BoardBorder.size = new Vector2(10.5f, 20.5f);
                //BoardBorder.size = new Vector2(BoardSize.x + (int)0.5f, BoardSize.y + (int)0.65f);
                BoardSprite.size = BoardSize;
                //Camera.main.orthographicSize = 20;
                break;

            case TetrisType.Pentomino:
                BoardSize = new Vector2Int(12, 24);
                BoardBorder.size = new Vector2(BoardSize.x + (int)0.5f, BoardSize.y + (int)0.65f);
                BoardSprite.size = BoardSize;
                //Camera.main.orthographicSize = 25;
                break;

            case TetrisType.Hexomino:
                BoardSize = new Vector2Int(14, 28);
                BoardBorder.size = new Vector2(BoardSize.x + (int)0.5f, BoardSize.y + (int)0.65f);
                BoardSprite.size = BoardSize;
                //Camera.main.orthographicSize = 30;
                break;
        }
    }
    private void InitializeBlocks()
    {
        switch (selectedType)
        {
            case TetrisType.Tetromino:
                tetrisBlockData_ = new TetrisBlockData[System.Enum.GetValues(typeof(TetrominoBlocks)).Length];
                for (int i = 0; i < tetrisBlockData_.Length; i++)
                {
                    tetrisBlockData_[i].TetrominoBlock = (TetrominoBlocks)i;
                    tetrisBlockData_[i].Initialize(selectedType);
                }
                break;
            case TetrisType.Pentomino:
                tetrisBlockData_ = new TetrisBlockData[System.Enum.GetValues(typeof(PentominoBlocks)).Length];
                for (int i = 0; i < tetrisBlockData_.Length; i++)
                {
                    tetrisBlockData_[i].PentominoBlock = (PentominoBlocks)i;
                    tetrisBlockData_[i].Initialize(selectedType);
                }
                break;
            case TetrisType.Hexomino:
                tetrisBlockData_ = new TetrisBlockData[System.Enum.GetValues(typeof(HexominoBlocks)).Length];
                for (int i = 0; i < tetrisBlockData_.Length; i++)
                {
                    tetrisBlockData_[i].HexominoBlock = (HexominoBlocks)i;
                    tetrisBlockData_[i].Initialize(selectedType);
                }
                break;
        }
    }

    public void Home()
    {
        SceneManager.LoadScene(0);
    }

    public void SpeedSelectionTab()
    {
        AudioManager.instance.Play(SoundNames.PopUp);
        UIManager.Instance.ShowPopup(UIPopup.SpeedSelectionPopUp);
    }

    public void Speeds(int value)
    {
        SetStepDelay((Speed)value);

        if (GameTourManager.Instance.SpeedPopupHand != null)
            GameTourManager.Instance.SpeedPopupHand.SetActive(false);

        GameTourManager.Instance.StartCoroutine(GameTourManager.Instance.ShowMarathonNewGameButton());

    }

    public void NewGameFromPause()
    {
        AudioManager.instance.Play(SoundNames.Click);
        GamePlay.Instance.CancelInvoke();
        GamePlay.Instance.StopAllCoroutines();

        switch (GamePlay.Instance.GameType)
        {
            case GameType.Marathon:
                OnNewGame();
                break;
            case GameType.TimeRush:
            case GameType.Classic:
                LevelHandler.instance.NewGame();
                break;
        }

        UIManager.Instance.HideAllPopUps();
    }

    public void OnNewGame()
    {
        AudioManager.instance.Play(SoundNames.Click);
        _board.NextPieces.Clear();
        _board.HoldBlocks.Clear();
        _board.UpdatePreviewGrids();
        _board.UpdateHeldGrid();

        _ = LoadSimpleTilemap();
        GamePlay.Instance.SelectGameMode(GameType.Marathon);
    }

    public void UniversalBack()
    {
        AudioManager.instance.Play(SoundNames.Click);
        _ = UIManager.Instance.panelHistory.Pop();
        UIManager.Instance.StartCoroutine(UIManager.Instance.ShowPanel(UIPanel.HomePanel));
        TabSelectors.Instance.SelectTab(TabName.Home);
    }

    public void HomeBTNClick()
    {
        SceneManager.LoadScene("MainMenu");
        AudioManager.instance.Play(SoundNames.Click);
        AudioManager.instance.Play(SoundNames.BackGround);

        Game.SetActive(false);
        UIManager.Instance.HideAllPopUps();

        UIManager.Instance.popupHistory.Clear();
        UIManager.Instance.currentPopup = UIPopup.None;
        UIManager.Instance.panelHistory.Clear();

        UIManager.Instance.StartCoroutine(UIManager.Instance.ShowPanel(UIPanel.HomePanel));

        TilemapSaveLoad.instance.DeleteExistingFile(GamePlay.Instance.GameType);

        GameTourManager.Instance.StartTutorialIfNeeded();
    }

    public void OnSettingBTN()
    {
        AudioManager.instance.Play(SoundNames.PopUp);
        UIManager.Instance.ShowPopup(UIPopup.SettingsPopup);
    }

    public void OnHowToPlayBTN()
    {
        AudioManager.instance.Play(SoundNames.PopUp);
        //UIManager.Instance.HidePopupWithCallback(UIPopup.SettingsPopup, () =>
        //{
        UIManager.Instance.ShowPopup(UIPopup.HowToPlay);
        //});
    }

    public void OnSoreBTN()
    {
        AudioManager.instance.Play(SoundNames.Click);
        UIManager.Instance.StartCoroutine(UIManager.Instance.ShowPanel(UIPanel.StorePanel));
    }

    public void OnProfileBTN()
    {
        AudioManager.instance.Play(SoundNames.Click);
        UIManager.Instance.StartCoroutine(UIManager.Instance.ShowPanel(UIPanel.ProfilePanel));
    }

    public void MerathonSetting_BTN()
    {
        Debug.Log("It's Merathon !!");
        AudioManager.instance.Play(SoundNames.Click);
        GamePlay.Instance.GameType = GameType.Marathon;
        UIManager.Instance.StartCoroutine(UIManager.Instance.ShowPanel(UIPanel.MerathonSetting));
    }

    public void TimeRushSetting_BTN()
    {
        Debug.Log("It's Timerush !!");
        AudioManager.instance.Play(SoundNames.Click);
        GamePlay.Instance.GameType = GameType.TimeRush;
        UIManager.Instance.StartCoroutine(UIManager.Instance.ShowPanel(UIPanel.TimeRushSetting));
    }

    public void ClassicSetting_BTN()
    {
        Debug.Log("It's Classic !!");
        AudioManager.instance.Play(SoundNames.Click);
        GamePlay.Instance.GameType = GameType.Classic;
        UIManager.Instance.StartCoroutine(UIManager.Instance.ShowPanel(UIPanel.ClassicSetting));
    }

    public void ProfileBack()
    {
        AudioManager.instance.Play(SoundNames.Click);
        UIManager.Instance.StartCoroutine(UIManager.Instance.ShowPanel(UIPanel.ProfilePanel));
    }

    public void OnChangeAvatar()
    {
        AudioManager.instance.Play(SoundNames.Click);
        UIManager.Instance.StartCoroutine(UIManager.Instance.ShowPanel(UIPanel.ChangeAVPanel));
    }
    public void OnChangeBGTheme()
    {
        AudioManager.instance.Play(SoundNames.Click);
        UIManager.Instance.StartCoroutine(UIManager.Instance.ShowPanel(UIPanel.ChangeBGTheme));
    }
    public void OnChangeBlockTheme()
    {
        AudioManager.instance.Play(SoundNames.Click);
        UIManager.Instance.StartCoroutine(UIManager.Instance.ShowPanel(UIPanel.ChangeBlockTheme));
    }

    public void Pause_BTN()
    {
        UIManager.Instance.ShowPopup(UIPopup.PausePopUp);
        AudioManager.instance.Play(SoundNames.PopUp);
        IsGamePause = true;
    }

    public void Coutinue_BTN()
    {
        AudioManager.instance.Play(SoundNames.Click);
        UIManager.Instance.HidePopup(UIPopup.PausePopUp);
        IsGamePause = false;
    }

    public void OnSpinPopClose()
    {
        AudioManager.instance.Play(SoundNames.Click);
        UIManager.Instance.HidePopup(UIPopup.FortunWheel);
    }

    public void OnHTPPopClose()
    {
        AudioManager.instance.Play(SoundNames.Click);
        UIManager.Instance.HidePopup(UIPopup.HowToPlay);
    }

    public void OnSettingPopClose()
    {
        UIManager.Instance.HidePopup(UIPopup.SettingsPopup);
        TabSelectors.Instance.SelectTab(TabName.Home);
    }

    public void OnSpeeedSelectPopClose()
    {
        if (GameTourManager.Instance.NeedToChange)
        {
            if (GameTourManager.Instance.SpeedPopupHand != null)
                GameTourManager.Instance.SpeedPopupHand.SetActive(false);

            GameTourManager.Instance.StartCoroutine(GameTourManager.Instance.ShowMarathonNewGameButton());
        }

        AudioManager.instance.Play(SoundNames.Click);
        UIManager.Instance.HidePopup(UIPopup.SpeedSelectionPopUp);
    }

    public void SpinWheel()
    {
        AudioManager.instance.Play(SoundNames.PopUp);
        UIManager.Instance.ShowPopup(UIPopup.FortunWheel);
    }

    public void QuitBTNYes()
    {
        AudioManager.instance.Play(SoundNames.Click);
        Application.Quit();
    }

    public void QuitBTNNo()
    {
        AudioManager.instance.Play(SoundNames.Click);
        UIManager.Instance.HidePopup(UIPopup.QuitPopUp);
    }

    public void GoToShop()
    {
        AudioManager.instance.Play(SoundNames.Click);
        UIManager.Instance.HidePopup(UIPopup.OutOfCoin);
        UIManager.Instance.StartCoroutine(UIManager.Instance.ShowPanel(UIPanel.StorePanel));
    }

    public void OutOfCoinsClose()
    {
        AudioManager.instance.Play(SoundNames.Click);
        UIManager.Instance.HidePopup(UIPopup.OutOfCoin);
    }

    public void StoreBackBTN()
    {
        AudioManager.instance.Play(SoundNames.Click);

        if (UIManager.Instance.panelHistory.Count > 0)
        {
            UIPanel previousPanel = UIManager.Instance.panelHistory.Pop();

            switch (previousPanel)
            {
                case UIPanel.ChangeAVPanel:
                case UIPanel.ChangeBGTheme:
                case UIPanel.ChangeBlockTheme:
                    UIManager.Instance.StartCoroutine(UIManager.Instance.ShowPanel(previousPanel));
                    break;

                default:
                    UIManager.Instance.StartCoroutine(UIManager.Instance.ShowPanel(UIPanel.HomePanel));
                    TabSelectors.Instance.SelectTab(TabName.Home);
                    break;
            }
        }
        else
        {
            UIManager.Instance.StartCoroutine(UIManager.Instance.ShowPanel(UIPanel.HomePanel));
            TabSelectors.Instance.SelectTab(TabName.Home);
        }
    }


    public Tilemap LoadLevel(LevelDetails details)
    {
        Game.SetActive(false);

        // Remove old tilemap if exists
        if (currentTilemapObj != null)
            Destroy(currentTilemapObj);

        // Spawn new tilemap
        currentTilemapObj = Instantiate(details.LevelPrefab, BoardTilemap);
        TilemapSkinUpdater temp = currentTilemapObj.AddComponent<TilemapSkinUpdater>();

        Map = currentTilemapObj.GetComponent<Tilemap>();
        _board.Tilemap = Map;

        temp.tilemap = Map;

        TilemapSaveLoad.instance.tilemap = Map;
        // Start mode
        switch (details.GameMode)
        {
            case GameMode.TimeRush:
                GamePlay.Instance.SelectGameMode(GameType.TimeRush);
                GamePlay.Instance.StartTimeRushMode(details);
                break;
            case GameMode.Classic:
                GamePlay.Instance.SelectGameMode(GameType.Classic);
                GamePlay.Instance.StartClassicMode(details);
                break;
        }
        Game.SetActive(true);
        Invoke(nameof(startdelay), 0.5f);

        return Map;
    }

    public Tilemap LoadSimpleTilemap()
    {
        Game.SetActive(false);

        // 🔥 Remove old tilemap if exists
        if (currentTilemapObj != null)
            Destroy(currentTilemapObj);

        // 🚀 Spawn new tilemap
        currentTilemapObj = Instantiate(MarathonTilemap, BoardTilemap);

        Map = currentTilemapObj.GetComponent<Tilemap>();
        _board.Tilemap = Map;

        TilemapSaveLoad.instance.tilemap = Map;

        Game.SetActive(true);
        Invoke(nameof(startdelay), 0.5f);
        return Map;
    }

    void startdelay()
    {
        IsGameOver = false;
    }

    void SetStepDelay(Speed speed)
    {
        switch (speed)
        {
            case Speed.Slow:
                StepDelay = 1f;
                SpeedSelectorFun(0);
                break;
            case Speed.Medium:
                StepDelay = 0.8f;
                SpeedSelectorFun(1);
                break;
            case Speed.Fast:
                StepDelay = 0.6f;
                SpeedSelectorFun(2);
                break;
            case Speed.VeryFast:
                StepDelay = 0.4f;
                SpeedSelectorFun(3);
                break;
        }
        selectedSpeed = speed;
        UIManager.Instance.HidePopup(UIPopup.SpeedSelectionPopUp);
    }

    // ---- SCORE MANAGEMENT ---
    public void AddScore(int amount)
    {
        if (amount <= 0) return;

        int currentScore = PlayerPrefs.GetInt("CurrentScore", 0);
        currentScore = amount;
        PlayerPrefs.SetInt("CurrentScore", currentScore);

        switch (GamePlay.Instance.GameType)
        {
            case GameType.Marathon:
                if (currentScore > MerathonHighestScore)
                {
                    MerathonHighestScore = currentScore;
                    GamePlay.Instance.MHighScore.text = MerathonHighestScore.ToString();
                    AchievementManager.instance.MerethonBest.text = MerathonHighestScore.ToString();
                    PlayerPrefs.SetInt("MerathonHighestScore", MerathonHighestScore);
                }
                break;

            case GameType.TimeRush:
                if (currentScore > TimerushBestScore)
                {
                    TimerushBestScore = currentScore;
                    AchievementManager.instance.TimrushBest.text = TimerushBestScore.ToString();
                    PlayerPrefs.SetInt("TimerushBestScore", TimerushBestScore);
                }
                break;

            case GameType.Classic:
                if (currentScore > ClassicBestScore)
                {
                    ClassicBestScore = currentScore;
                    PlayerPrefs.SetInt("ClassicBestScore", ClassicBestScore);
                }
                break;
        }
    }

    public void AddClearedLines(int count)
    {
        if (count <= 0) return;

        TotalLineCleared += count;
        AchievementManager.instance.Totalline.text = TotalLineCleared.ToString();
        PlayerPrefs.SetInt("TotalLineCleared", TotalLineCleared);
    }

    public void UpdateTimerushScore(int score)
    {
        if (score > TimerushBestScore)
        {
            TimerushBestScore = score;
            PlayerPrefs.SetInt("TimerushBestScore", TimerushBestScore);
        }
    }

    public int GetCurrentScore()
    {
        return PlayerPrefs.GetInt("CurrentScore", 0);
    }

    public void ResetCurrentScore()
    {
        PlayerPrefs.SetInt("CurrentScore", 0);
    }

    private void LoadStats()
    {
        MerathonHighestScore = PlayerPrefs.GetInt("MerathonHighestScore", 00);
        TotalLineCleared = PlayerPrefs.GetInt("TotalLineCleared", 00);
        TimerushBestScore = PlayerPrefs.GetInt("TimerushBestScore", 00);
        ClassicBestScore = PlayerPrefs.GetInt("ClassicBestScore", 00);

        AchievementManager.instance.MerethonBest.text = MerathonHighestScore.ToString();
        AchievementManager.instance.TimrushBest.text = TimerushBestScore.ToString();
        AchievementManager.instance.Totalline.text = TotalLineCleared.ToString();
    }

    // ---- TOUCH SENSITIVITY ----
    public void SetTouchSensitivity(float value)
    {
        PlayerPrefs.SetFloat(SensitivityKey, value);
        PlayerPrefs.Save();
        OnSensitivityChanged?.Invoke(value);
        Debug.Log("Touch Sensitivity set to " + value);
    }

    public float GetTouchSensitivity()
    {
        return PlayerPrefs.GetFloat(SensitivityKey, 1.0f);
    }

    private void LoadSettings()
    {
        OnSensitivityChanged?.Invoke(GetTouchSensitivity());
    }

    private void SpinWheelActivation()
    {
        bool allTutorialsDone = PlayerPrefs.GetInt("AllTutorialsDone", 0) == 1;
        if (CanShowSpinWheel() && UIManager.Instance.GetPanelType(UIManager.Instance.currentPanel) == UIPanel.HomePanel && allTutorialsDone)
        {
            TabSelectors.Instance.SelectTab(TabName.Home);
            UIManager.Instance.HideAllPopUps();
            AudioManager.instance.Play(SoundNames.PopUp);
            UIManager.Instance.ShowPopup(UIPopup.FortunWheel);
        }
        else
        {
            CurrentSpinDay = PlayerPrefs.GetInt(SpinDayCountKey, 1);
        }

        Debug.Log("Today is spin day: " + CurrentSpinDay);
    }

    private bool CanShowSpinWheel()
    {
        if (!PlayerPrefs.HasKey(LastSpinTimeKey))
            return true;

        DateTime lastSpin = DateTime.Parse(PlayerPrefs.GetString(LastSpinTimeKey));
        TimeSpan timeSince = DateTime.Now - lastSpin;

        return timeSince.TotalHours >= 24;
    }

    private int GetAndIncrementSpinDay()
    {
        int day = PlayerPrefs.GetInt(SpinDayCountKey, 1);
        PlayerPrefs.SetInt(SpinDayCountKey, day + 1);
        return day;
    }

    public void OnSpinWheelUsed()
    {
        CurrentSpinDay = GetAndIncrementSpinDay();
        PlayerPrefs.SetString(LastSpinTimeKey, DateTime.Now.ToString());
        PlayerPrefs.Save();
    }

    public void ResetSpinData() // Optional: Call this for testing or reset
    {
        PlayerPrefs.DeleteKey(LastSpinTimeKey);
        PlayerPrefs.DeleteKey(SpinDayCountKey);
    }
}

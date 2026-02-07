using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public enum GameType
{
    Marathon, TimeRush, Classic
}

public class GamePlay : MonoBehaviour
{
    public static GamePlay Instance;

    [Header("Game Mode")]
    public GameType GameType;
    public bool IsSuccess = false;

    [Header("Level-Based UI")]
    [Space(2)]
    public TextMeshProUGUI Target;
    public TextMeshProUGUI Type;
    public TMP_Text Value;
    public TextMeshProUGUI Timer;
    public TextMeshProUGUI LevelIndex;
    [Space]
    public TextMeshProUGUI Head_ForWin;
    public TextMeshProUGUI Head_ForLose;
    [Space]
    public TextMeshProUGUI LevelWinAmount;
    [Space]
    public int Total_LOL = 0;
    public int Total_SOL = 0;

    [Header("Marathon UI")]
    [Space(2)]
    public TextMeshProUGUI MLines;
    public TextMeshProUGUI MScores;
    public TextMeshProUGUI MLevel;
    public TextMeshProUGUI MHighScore;
    [Space]
    public TextMeshProUGUI allTimeBest;
    public TextMeshProUGUI winAmount;

    [Space]
    public int Total_LOM = 0;
    public int Total_SOM = 0;

    [Header("Level Requirements")]
    [Space(2)]
    public int ScoreNeeded = 0;
    public int LineNeeded = 0;

    [Header("Internal Tracking")]
    [Space(2)]
    [ReadOnlyInInspector] public int tm = 0;
    [ReadOnlyInInspector] public int moves = 0;
    [ReadOnlyInInspector] public LevelDetails Details;

    [Header("Particles")]
    public Transform ParticleParent;
    public GameObject LevelUpParticle;
    public GameObject SpeedUpParticle;
    public GameObject LevelClearedParticle;
    public GameObject BlockOutParticle;
    public GameObject TimeOutParticle;
    public GameObject MovesOutParticle;
    public GameObject Score_10;
    public GameObject Score_25;
    public GameObject Score_40;
    public GameObject Score_60;
    public GameObject Score_100;

    [Header("Boosters")]
    [SerializeField] private int CurrentSpeed;
    [SerializeField] private float minStepDelay = 0.15f;
    [SerializeField] private float maxStepDelay = 1.25f;
    [SerializeField] private float stepBoostAmount = 0.1f;

    private void Awake()
    {
        Instance = this;
    }

    public void SelectGameMode(GameType selectedMode)
    {
        GameType = selectedMode;
        Total_LOM = 0;
        Total_SOM = 0;

        switch (GameType)
        {
            case GameType.Marathon:
                AudioManager.instance.Play(SoundNames.Marathon);
                UIManager.Instance.StartCoroutine(UIManager.Instance.ShowPanel(UIPanel.GamePanelForMarathon));
                MLines.text = Total_LOM.ToString();
                MScores.text = Total_SOM.ToString();
                CurrentSpeed = ((int)GameManager.Instance.selectedSpeed);
                MHighScore.text = GameManager.Instance.MerathonHighestScore.ToString();
                MLevel.text = CurrentSpeed.ToString();
                break;
            case GameType.TimeRush:
                AudioManager.instance.Play(SoundNames.TimeRush);
                UIManager.Instance.StartCoroutine(UIManager.Instance.ShowPanel(UIPanel.GamePanelForLevls));
                break;
            case GameType.Classic:
                AudioManager.instance.Play(SoundNames.Classic);
                UIManager.Instance.StartCoroutine(UIManager.Instance.ShowPanel(UIPanel.GamePanelForLevls));
                break;
        }
    }

    public void StartTimeRushMode(LevelDetails levelDetails)
    {
        Timer.text = "00:00";
        Target.text = "Time Left";
        DataAssign(levelDetails);

        int minutes = levelDetails.TimeLimit / 60;
        int seconds = levelDetails.TimeLimit % 60;
        Timer.text = string.Format("{0:00}:{1:00}", minutes, seconds);

        switch (levelDetails.TargetType)
        {
            case LevelTargetType.LinesOnly:
                Value.text = "<size=15>DESTROY</size> <size=23>" + LineNeeded + "</size> <size=15>LINES</size>";
                break;

            case LevelTargetType.ScoreOnly:
                Value.text = "<size=15>REACH</size> <size=23>" + ScoreNeeded + "</size> <size=15>POINTS</size>";
                break;

            case LevelTargetType.Both:
                Value.text = "<size=15>DESTROY</size> <size=23>" + LineNeeded + "</size> <size=15>AND REACH</size> <size=23>" + ScoreNeeded + "</size> <size=15>POINTS</size>";
                break;
        }

        StartClock(levelDetails.TimeLimit);
        Debug.LogError("TimeRush Mode Started! Set a time limit.");
    }

    private void DataAssign(LevelDetails levelDetails)
    {
        Details = levelDetails;
        LineNeeded = levelDetails.LinesToDestroy;
        ScoreNeeded = levelDetails.ScoreToReach;

        LevelIndex.text = Details.Level.ToString();
    }

    public void StartClassicMode(LevelDetails levelDetails)
    {
        Target.text = "Moves";

        DataAssign(levelDetails);

        moves = levelDetails.MoveLimit;
        totalMoves = levelDetails.MoveLimit;
        Timer.text = moves.ToString();

        switch (levelDetails.TargetType)
        {
            case LevelTargetType.LinesOnly:
                Value.text = "<size=15>DESTROY</size> <size=23>" + LineNeeded + "</size> <size=15>LINES</size>";
                break;

            case LevelTargetType.ScoreOnly:
                Value.text = "<size=15>REACH</size> <size=23>" + ScoreNeeded + "</size> <size=15>POINTS</size>";
                break;

            case LevelTargetType.Both:
                Value.text = "<size=15>DESTROY</size> <size=23>" + LineNeeded + "</size> <size=15>AND REACH</size> <size=23>" + ScoreNeeded + "</size> <size=15>POINTS</size>";
                break;
        }

        Debug.Log("Classic Mode Started! Set normal gameplay.");
    }


    void StartClock(int timer)
    {
        tm = timer;
        int minutes = timer / 60;
        int seconds = timer % 60;
        Timer.text = string.Format("{0:00}:{1:00}", minutes, seconds);

        InvokeRepeating(nameof(TicToc), 0, 1);
    }

    int totalMoves = 0;
    int lastCheckpoint = 0;

    public void MovesChecker()
    {
        if (GameManager.Instance.IsGameOver) return;

        if (moves > 0)
        {
            moves--;
            Timer.text = moves.ToString();

            int movesReduced = totalMoves - moves;
            if (movesReduced != 0 && movesReduced % 25 == 0 && movesReduced != lastCheckpoint)
            {
                lastCheckpoint = movesReduced;
                SpeedBooster(SpeedUpParticle);
            }
        }
        else if (moves == 0)
        {
            Targets();
        }
    }


    int lastMinute = -1;
    void TicToc()
    {
        if (GameManager.Instance.IsGameOver || GameTourManager.Instance.IsTutorial || GameManager.Instance.IsGamePause) return;

        if (tm > 0)
        {
            tm--;
            int minutes = tm / 60;
            int seconds = tm % 60;
            Timer.text = string.Format("{0:00}:{1:00}", minutes, seconds);

            if (minutes != lastMinute)
            {
                lastMinute = minutes;
                SpeedBooster(SpeedUpParticle);
            }
        }
        else if (tm == 0)
        {
            Targets();
        }
    }

    public void Targets()
    {
        Debug.Log("Checking end of game conditions...");

        if (GameType == GameType.TimeRush || GameType == GameType.Classic)
        {
            IsSuccess = CheckWinCondition();
            Debug.Log(IsSuccess
                ? "<color=lime><b> You Won!!</b></color>"
                : "<color=red><b> You Lost!!</b></color>");
        }

        GameManager.Instance.IsGameOver = true;
        StartCoroutine(EndLevel(IsSuccess));
    }

    private bool CheckWinCondition()
    {
        switch (Details.TargetType)
        {
            case LevelTargetType.LinesOnly:
                return LineNeeded == 0;
            case LevelTargetType.ScoreOnly:
                return ScoreNeeded == 0;
            case LevelTargetType.Both:
                return LineNeeded == 0 && ScoreNeeded == 0;
            default:
                return false;
        }
    }


    public void TaskChecker()
    {
        if (GameType == GameType.Marathon)
        {
            HandleMarathonProgress();
            return;
        }

        HandleProgress();

        if (GameManager.Instance.IsGameOver)
            StartCoroutine(EndLevel(IsSuccess));
    }

    private void HandleMarathonProgress()
    {
        Total_LOM++;
        Total_SOM += GameManager.Instance.MultipleScore;
        MLines.text = Total_LOM.ToString();
        MScores.text = Total_SOM.ToString();

        if (Total_SOM >= 1500)
        {
            Debug.Log("call for unlock merethon!!");
            AchievementManager.instance.UnlockAchievement("Merethon");
        }

        GameManager.Instance.TotalCoinOfPhase = (Total_LOM * 5);

        if (Total_LOM % 10 == 0)
        {
            SpeedBooster(LevelUpParticle);
        }
    }

    void SpeedBooster(GameObject Particle)
    {
        AudioManager.instance.Play(SoundNames.LevelUp);
        var activePiece = GameManager.Instance._board.ActivePiece;

        if (activePiece != null)
        {
            CurrentSpeed++;
            MLevel.text = CurrentSpeed.ToString();

            GameObject _particle = Instantiate(Particle, ParticleParent);
            Destroy(_particle, 5f);

            GameManager.Instance.StepDelay -= stepBoostAmount;
            GameManager.Instance.StepDelay = Mathf.Clamp(GameManager.Instance.StepDelay, minStepDelay, maxStepDelay);

            activePiece.stepDelay = GameManager.Instance.StepDelay;
        }
    }

    private void HandleProgress()
    {
        switch (Details.TargetType)
        {
            case LevelTargetType.LinesOnly:
                UpdateLines();
                break;
            case LevelTargetType.ScoreOnly:
                UpdateScore();
                break;
            case LevelTargetType.Both:
                UpdateLinesAndScore();
                break;
        }
    }

    private void UpdateLines()
    {
        LineNeeded = Mathf.Max(0, LineNeeded - 1);
        Value.text = $"DESTROY {LineNeeded} LINES";
        Total_LOL++;

        if (LineNeeded == 0)
            DeclareWin();
    }

    private void UpdateScore()
    {
        ScoreNeeded = Mathf.Max(0, ScoreNeeded - GameManager.Instance.MultipleScore);
        Value.text = $"REACH {ScoreNeeded} SCORE";
        Total_SOL += GameManager.Instance.MultipleScore;

        if (ScoreNeeded == 0)
            DeclareWin();
    }

    private void UpdateLinesAndScore()
    {
        LineNeeded = Mathf.Max(0, LineNeeded - 1);
        ScoreNeeded = Mathf.Max(0, ScoreNeeded - GameManager.Instance.MultipleScore);
        Value.text = $"DESTROY {LineNeeded} AND REACH {ScoreNeeded} SCORE";

        Total_LOL++;
        Total_SOL += GameManager.Instance.MultipleScore;

        if (LineNeeded == 0 && ScoreNeeded == 0)
            DeclareWin();
    }

    public IEnumerator EndLevel(bool success)
    {
        GameManager.Instance._ghost.tilemap.ClearAllTiles();

        HighScoreSave(GameType);

        Debug.Log(success
            ? "<color=lime><b> LEVEL COMPLETED! </b></color>"
            : "<color=red><b> LEVEL FAILED! </b></color>");

        GameObject _particle = null;

        if (success)
        {
            _particle = Instantiate(LevelClearedParticle, ParticleParent);
        }
        else
        {
            if (GameType == GameType.TimeRush)
                _particle = Instantiate(TimeOutParticle, ParticleParent);
            else if (GameType == GameType.Classic)
                _particle = Instantiate(MovesOutParticle, ParticleParent);
        }

        Destroy(_particle, 5f);

        yield return new WaitForSeconds(2.65f);           
        UIManager.Instance.HidePopup(UIPopup.PausePopUp);
        AudioManager.instance.Play(SoundNames.PopUp);
        if (success)
        {
            switch (Details.GameMode)
            {
                case GameMode.TimeRush:
                    if (Details.Level >= 10)
                        AchievementManager.instance.UnlockAchievement("TimeRush");
                    break;
                case GameMode.Classic:
                    if (Details.Level >= 5)
                        AchievementManager.instance.UnlockAchievement("Classic");
                    break;
            }

            AudioManager.instance.Play(SoundNames.Win);
            Head_ForWin.text = "Level " + Details.Level + " Cleared!";
            LevelWinAmount.text = Details.LevelValue.ToString();
            CoinManager.Instance.AddCoins(Details.LevelValue);
            UIManager.Instance.ShowPopup(UIPopup.WinPopUp);

            LevelHandler.instance.SetLevelComplete();
        }
        else
        {
            AudioManager.instance.Play(SoundNames.Lose);
            Head_ForLose.text = "Level " + Details.Level + " Failed!";
            UIManager.Instance.ShowPopup(UIPopup.LosePopUpForLevel);
        }

        CancelInvoke();
        StopAllCoroutines();
        UIManager.Instance.StopAllCoroutines();

        GameManager.Instance.StepDelay = 1f;
        GameManager.Instance._board.ActivePiece.stepDelay = 1f;
    }

    private void DeclareWin()
    {
        Debug.Log("<color=lime><b>YOU WON!!</b></color>");
        GameManager.Instance.IsGameOver = true;
        IsSuccess = true;
    }

    public void DataSetupForMerathon()
    {
        allTimeBest.text = GameManager.Instance.MerathonHighestScore.ToString();
        winAmount.text = GameManager.Instance.TotalCoinOfPhase.ToString();
    }

    public void OnPlayAgain()
    {
        Total_LOM = 0;
        Total_SOM = 0;
        MLines.text = Total_LOM.ToString();
        MScores.text = Total_SOM.ToString();

        GameManager.Instance._board.NextPieces.Clear();
        GameManager.Instance._board.HoldBlocks.Clear();
        GameManager.Instance._board.UpdatePreviewGrids();
        GameManager.Instance._board.UpdateHeldGrid();

        GameManager.Instance.StepDelay = 1f;
        GameManager.Instance._board.ActivePiece.stepDelay = 1f;

        GameManager.Instance._ghost.tilemap.ClearAllTiles();
        CancelInvoke();
        StopAllCoroutines();

        if (GameType == GameType.Marathon)
        {
            GameManager.Instance.TotalCoinOfPhase = 0;
            GameManager.Instance.LoadSimpleTilemap();
            UIManager.Instance.HidePopup(UIPopup.LosePopUp);
        }
        else
        {
            int currentLevel = LevelHandler.instance.CurrentLevel;
            LevelDetails currentDetails = LevelHandler.instance.GetLevelByIndex(currentLevel);
            UIManager.Instance.HidePopup(UIPopup.LosePopUpForLevel);

            if (currentDetails != null)
            {
                GameManager.Instance.LoadLevel(currentDetails);
            }
            else
            {
                Debug.LogWarning("Invalid current level: " + currentLevel);
            }
        }

        Total_LOM = 0;
        Total_SOM = 0;
        MLines.text = Total_LOM.ToString();
        MScores.text = Total_SOM.ToString();

        TilemapSaveLoad.instance.DeleteExistingFile(GameType);
    }

    public void OnNextLevel()
    {
        GameManager.Instance.StepDelay = 1f;
        GameManager.Instance._board.ActivePiece.stepDelay = 1f;

        GameManager.Instance._ghost.tilemap.ClearAllTiles();
        CancelInvoke();
        StopAllCoroutines();

        int nextIndex = Details.Level;
        LevelDetails nextLevel = LevelHandler.instance.GetLevelByIndex(nextIndex + 1);
        if (nextLevel != null)
        {
            GameManager.Instance.LoadLevel(nextLevel);
        }
        else
        {
            Debug.Log("No more levels!");
        }

        UIManager.Instance.HidePopup(UIPopup.WinPopUp);
        TilemapSaveLoad.instance.DeleteExistingFile(GamePlay.Instance.GameType);
    }

    public void OnSaveAndQuit()
    {
        GameManager.Instance.IsGameOver = true;
        GameManager.Instance._ghost.tilemap.ClearAllTiles();
        GameManager.Instance._board.ClearActivePiece();

        switch (GameType)
        {
            case GameType.Marathon:
                SaveGameOfMarathon();
                break;
            case GameType.TimeRush:
                SaveGameOfTimeRush();
                break;
            case GameType.Classic:
                SaveGameOfClassic();
                break;
        }

        SceneManager.LoadScene("MainMenu");
        CancelInvoke();
        StopAllCoroutines();
    }

    private void SaveGameOfMarathon()
    {
        SaveMerathon saveData = new SaveMerathon
        {
            ScoreReached = Total_SOM,
            CurrentSpeedLevel = CurrentSpeed,
            LineDestroyed = Total_LOM,
            HighestScored = GameManager.Instance.MerathonHighestScore,
            CurrentSpeed = GameManager.Instance._board.ActivePiece.stepDelay
        };

        TilemapSaveLoad.instance.SaveMarathon(saveData);
    }

    private void SaveGameOfTimeRush()
    {
        SaveTimeRush saveData = new SaveTimeRush
        {
            Level = Details.Level,
            TimeLeft = tm,
            ScoreTarget = ScoreNeeded,
            LineTarget = LineNeeded,
            LevelTargetType = Details.TargetType,
            CurrentSpeed = GameManager.Instance._board.ActivePiece.stepDelay
        };

        TilemapSaveLoad.instance.SaveTimeRush(saveData);
    }

    private void SaveGameOfClassic()
    {
        SaveClassic saveData = new SaveClassic
        {
            Level = Details.Level,
            MoveLeft = moves,
            ScoreTarget = ScoreNeeded,
            LineTarget = LineNeeded,
            LevelTargetType = Details.TargetType,
            CurrentSpeed = GameManager.Instance._board.ActivePiece.stepDelay
        };

        TilemapSaveLoad.instance.SaveClassic(saveData);
    }

    public void OnContinueClicked()
    {
        CancelInvoke();
        StopAllCoroutines();

        switch (GameType)
        {
            case GameType.Marathon:
                SaveMerathon savedDataMarathon = TilemapSaveLoad.instance.LoadMarathon(GameManager.Instance.LoadSimpleTilemap());

                if (savedDataMarathon != null)
                {
                    Total_SOM = savedDataMarathon.ScoreReached;
                    CurrentSpeed = savedDataMarathon.CurrentSpeedLevel;
                    Total_LOM = savedDataMarathon.LineDestroyed;
                    GameManager.Instance.MerathonHighestScore = savedDataMarathon.HighestScored;
                    GameManager.Instance._board.ActivePiece.stepDelay = savedDataMarathon.CurrentSpeed;

                    MLines.text = Total_LOM.ToString();
                    MScores.text = Total_SOM.ToString();
                    MHighScore.text = GameManager.Instance.MerathonHighestScore.ToString();
                    MLevel.text = CurrentSpeed.ToString();
                    AudioManager.instance.Play(SoundNames.Marathon);

                    UIManager.Instance.StartCoroutine(UIManager.Instance.ShowPanel(UIPanel.GamePanelForMarathon));
                }
                break;

            case GameType.TimeRush:
                SaveTimeRush savedDataTimeRush = TilemapSaveLoad.instance.LoadTimeRush(GameManager.Instance.LoadSimpleTilemap());

                if (savedDataTimeRush != null)
                {
                    GameManager.Instance.StepDelay = savedDataTimeRush.CurrentSpeed;
                    GameManager.Instance._board.ActivePiece.stepDelay = savedDataTimeRush.CurrentSpeed;

                    LineNeeded = savedDataTimeRush.LineTarget;
                    ScoreNeeded = savedDataTimeRush.ScoreTarget;

                    Target.text = "Time Left";

                    int minutes = tm / 60;
                    int seconds = tm % 60;
                    Timer.text = string.Format("{0:00}:{1:00}", minutes, seconds);

                    LevelIndex.text = savedDataTimeRush.Level.ToString();

                    Details = LevelHandler.instance.GetLevelByIndex(savedDataTimeRush.Level);

                    switch (savedDataTimeRush.LevelTargetType)
                    {
                        case LevelTargetType.LinesOnly:
                            Value.text = "<size=15>DESTROY</size> <size=23>" + LineNeeded + "</size> <size=15>LINES</size>";
                            break;

                        case LevelTargetType.ScoreOnly:
                            Value.text = "<size=15>REACH</size> <size=23>" + ScoreNeeded + "</size> <size=15>POINTS</size>";
                            break;

                        case LevelTargetType.Both:
                            Value.text = "<size=15>DESTROY</size> <size=23>" + LineNeeded + "</size> <size=15>AND REACH</size> <size=23>" + ScoreNeeded + "</size> <size=15>POINTS</size>";
                            break;
                    }

                    StartClock(savedDataTimeRush.TimeLeft);
                    Debug.Log("TimeRush Mode Started! Set a time limit.");

                    SelectGameMode(GameType.TimeRush); 
                    UIManager.Instance.StartCoroutine(UIManager.Instance.ShowPanel(UIPanel.GamePanelForLevls));
                }
                break;

            case GameType.Classic:
                SaveClassic savedDataClassic = TilemapSaveLoad.instance.LoadClassic(GameManager.Instance.LoadSimpleTilemap());

                if (savedDataClassic != null)
                {
                    GameManager.Instance.StepDelay = savedDataClassic.CurrentSpeed;
                    GameManager.Instance._board.ActivePiece.stepDelay = savedDataClassic.CurrentSpeed;

                    LineNeeded = savedDataClassic.LineTarget;
                    ScoreNeeded = savedDataClassic.ScoreTarget;

                    Target.text = "Moves";
                    Timer.text = savedDataClassic.MoveLeft.ToString();
                    LevelIndex.text = savedDataClassic.Level.ToString();

                    moves = savedDataClassic.MoveLeft;

                    Details = LevelHandler.instance.GetLevelByIndex(savedDataClassic.Level);

                    switch (savedDataClassic.LevelTargetType)
                    {
                        case LevelTargetType.LinesOnly:
                            Value.text = "<size=15>DESTROY</size> <size=23>" + LineNeeded + "</size> <size=15>LINES</size>";
                            break;

                        case LevelTargetType.ScoreOnly:
                            Value.text = "<size=15>REACH</size> <size=23>" + ScoreNeeded + "</size> <size=15>POINTS</size>";
                            break;

                        case LevelTargetType.Both:
                            Value.text = "<size=15>DESTROY</size> <size=23>" + LineNeeded + "</size> <size=15>AND REACH</size> <size=23>" + ScoreNeeded + "</size> <size=15>POINTS</size>";
                            break;
                    }

                    Debug.Log("TimeRush Mode Started! Set a time limit.");

                    SelectGameMode(GameType.Classic);
                    UIManager.Instance.StartCoroutine(UIManager.Instance.ShowPanel(UIPanel.GamePanelForLevls));
                }
                break;
        }
    }

    public void HighScoreSave(GameType gameType)
    {
        switch (gameType)
        {
            case GameType.Marathon:
                GameManager.Instance.AddScore(Total_SOM);
                break;

            case GameType.TimeRush:
                GameManager.Instance.AddScore(Total_SOL);
                break;

            case GameType.Classic:
                break;
        }
    }
}

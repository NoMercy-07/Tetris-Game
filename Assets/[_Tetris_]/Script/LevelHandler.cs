using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class LevelHandler : MonoBehaviour
{
    public static LevelHandler instance;

    public LevelDefine TimeRush;
    public LevelDefine Classic;

    private void Awake()
    {
        instance = this;
    }

    /// <summary>
    /// Automatically determines current game mode from GamePlay.Instance.GameType
    /// </summary>
    private GameMode CurrentMode => GamePlay.Instance.GameType == GameType.TimeRush
        ? GameMode.TimeRush
        : GameMode.Classic;

    /// <summary>
    /// Gets the current playable level based on selected mode
    /// </summary>
    public int CurrentLevel
    {
        get
        {
            string key = GetModeKey();
            return PlayerPrefs.GetInt(key, 1); // Default to level 1
        }
        set
        {
            string key = GetModeKey();
            PlayerPrefs.SetInt(key, value);
        }
    }

    /// <summary>
    /// Returns PlayerPrefs key for the selected mode
    /// </summary>
    private string GetModeKey()
    {
        return CurrentMode == GameMode.TimeRush ? "CurrentLevel_TimeRush" : "CurrentLevel_Classic";
    }

    /// <summary>
    /// Retrieves LevelDetails of the given level number for the current mode
    /// </summary>
    public LevelDetails GetLevelByIndex(int level)
    {
        List<LevelDetails> levels = CurrentMode == GameMode.TimeRush
            ? TimeRush.LevelDetails
            : Classic.LevelDetails;

        return levels.FirstOrDefault(lvl => lvl.Level == level);
    }

    /// <summary>
    /// Starts the current level based on selected mode
    /// </summary>
    public void NewGame()
    {
        AudioManager.instance.Play(SoundNames.Click);
        int levelToPlay = CurrentLevel;
        LevelDetails levelDetails = GetLevelByIndex(levelToPlay);

        if (levelDetails != null)
        {
            Debug.Log("Starting " + CurrentMode + " - Level " + levelToPlay);
            GameManager.Instance.LoadLevel(levelDetails);
            // Example: SceneManager.LoadScene(levelDetails.SceneName);
        }
        else
        {
            Debug.LogWarning("No more levels to play in " + CurrentMode);
        }
    }

    /// <summary>
    /// Call after completing a level to unlock the next one for this mode
    /// </summary>
    public void SetLevelComplete()
    {
        CurrentLevel += 1;
        Debug.Log(CurrentMode + " - Level completed! Next level is " + CurrentLevel);
    }

    /// <summary>
    /// Resets all saved progress for both game modes
    /// </summary>
    public void ResetAllProgress()
    {
        PlayerPrefs.DeleteKey("CurrentLevel_TimeRush");
        PlayerPrefs.DeleteKey("CurrentLevel_Classic");
        Debug.Log("All progress reset.");
    }
}

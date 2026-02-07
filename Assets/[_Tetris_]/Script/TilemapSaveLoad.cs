using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;
using UnityEngine.Purchasing.MiniJSON;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

[System.Serializable]
public class SaveMerathon
{
    public int LineDestroyed;
    public int CurrentSpeedLevel;
    public int ScoreReached;
    public int HighestScored;
    public float CurrentSpeed;
}

[System.Serializable]
public class SaveTimeRush
{
    public int Level;
    public int TimeLeft;
    public int ScoreTarget;
    public int LineTarget;
    public LevelTargetType LevelTargetType;
    public float CurrentSpeed;
}

[System.Serializable]
public class SaveClassic
{
    public int Level;
    public int MoveLeft;
    public int ScoreTarget;
    public int LineTarget;
    public LevelTargetType LevelTargetType;
    public float CurrentSpeed;
}

[System.Serializable]
public class TileData
{
    public Vector3Int position;
    public string tileName;
}

[System.Serializable]
public class TilemapSaveData
{
    public List<TileData> tiles = new List<TileData>();
}

public class TilemapSaveLoad : MonoBehaviour
{
    public static TilemapSaveLoad instance;

    public Tilemap tilemap;
    public Tile[] allTiles;

    public Button merathonContinue;
    public Button timerushContinue;
    public Button classicContinue;

    public TextMeshProUGUI merathonText;
    public TextMeshProUGUI timerushText;
    public TextMeshProUGUI classicText;


    private string pathMarathon => Application.persistentDataPath + "/tetris_marathon.json";
    private string pathTimeRush => Application.persistentDataPath + "/tetris_timerush.json";
    private string pathClassic => Application.persistentDataPath + "/tetris_classic.json";

    private string pathMarathonTilemap => Application.persistentDataPath + "/tilemap_marathon.json";
    private string pathTimeRushTilemap => Application.persistentDataPath + "/tilemap_timerush.json";
    private string pathClassicTilemap => Application.persistentDataPath + "/tilemap_classic.json";

    private void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);

        CheckAllSavesAndToggleButtons();
        Debug.Log(Application.persistentDataPath);

    }

    #region Tilemap Save & Load

    public void SaveTilemap(string path)
    {
        TilemapSaveData data = new TilemapSaveData();

        foreach (var pos in tilemap.cellBounds.allPositionsWithin)
        {
            TileBase tile = tilemap.GetTile(pos);
            if (tile != null)
            {
                data.tiles.Add(new TileData
                {
                    position = pos,
                    tileName = GetDefaultTileName(tile)
                });
            }
        }

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(path, json);

        Debug.Log($"[SaveTilemap] Saved {data.tiles.Count} tiles to path: {path}\n{json}");
    }

    string GetDefaultTileName(TileBase tile)
    {
        Tile[] selected = SkinsManager.instance.GetCurrentTiles();
        Tile[] defaultTiles = SkinsManager.instance.tileSkins[0].tiles;

        for (int i = 0; i < selected.Length; i++)
        {
            if (tile == selected[i]) // Compare reference from current skin
            {
                return defaultTiles[i].name; // Save as default skin name
            }
        }

        // fallback if tile not part of skin
        return tile.name;
    }


    public void LoadTilemap(Tilemap targetMap, string path)
    {
        if (!File.Exists(path))
        {
            Debug.LogWarning($"[LoadTilemap] File not found at path: {path}");
            return;
        }

        string json = File.ReadAllText(path);
        TilemapSaveData data = JsonUtility.FromJson<TilemapSaveData>(json);

        Debug.Log($"[LoadTilemap] Loaded {data.tiles.Count} tiles from path: {path}\n{json}");

        tilemap = targetMap;
        tilemap.ClearAllTiles();

        foreach (var tileData in data.tiles)
        {
            TileBase tile = GetTileByDefaultSkinName(tileData.tileName);
            if (tile != null)
            {
                tilemap.SetTile(tileData.position, tile);
            }
            else
            {
                Debug.LogWarning($"[LoadTilemap] Tile not found by name: {tileData.tileName}");
            }
        }
    }


    private TileBase GetTileByDefaultSkinName(string name)
    {
        // Always compare with the default skin (index 0)
        Tile[] defaultTiles = SkinsManager.instance.tileSkins[0].tiles;
        Tile[] selectedTiles = SkinsManager.instance.GetCurrentTiles();

        for (int i = 0; i < defaultTiles.Length; i++)
        {
            if (defaultTiles[i].name == name)
            {
                return selectedTiles[i]; // Return the skin-mapped tile
            }
        }

        Debug.LogWarning($"[SkinLoader] No tile matched with name: {name}");
        return null;
    }


    private TileBase GetTileByName(string name)
    {
        foreach (var tile in allTiles)
        {
            if (tile != null && tile.name == name)
                return tile;
        }
        return null;
    }

    #endregion

    #region Marathon

    public void SaveMarathon(SaveMerathon data)
    {
        SaveTilemap(pathMarathonTilemap);
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(pathMarathon, json);
        Debug.Log($"[SaveMarathon] Saved data:\n{json}");
    }

    public SaveMerathon LoadMarathon(Tilemap map)
    {
        LoadTilemap(map, pathMarathonTilemap);
        if (!File.Exists(pathMarathon))
        {
            Debug.LogWarning("[LoadMarathon] No save file found.");
            return null;
        }

        string json = File.ReadAllText(pathMarathon);
        Debug.Log($"[LoadMarathon] Loaded data:\n{json}");          
        return JsonUtility.FromJson<SaveMerathon>(json);
    }

    public bool MarathonSaveExists()       
    {
        return File.Exists(pathMarathon) && File.Exists(pathMarathonTilemap);
    }

    #endregion

    #region TimeRush

    public void SaveTimeRush(SaveTimeRush data)
    {
        SaveTilemap(pathTimeRushTilemap);
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(pathTimeRush, json);
        Debug.Log($"[SaveTimeRush] Saved data:\n{json}");
    }

    public SaveTimeRush LoadTimeRush(Tilemap map)
    {
        LoadTilemap(map, pathTimeRushTilemap);
        if (!File.Exists(pathTimeRush))
        {
            Debug.LogWarning("[LoadTimeRush] No save file found.");
            return null;
        }

        string json = File.ReadAllText(pathTimeRush);
        Debug.Log($"[LoadTimeRush] Loaded data:\n{json}");
        return JsonUtility.FromJson<SaveTimeRush>(json);
    }

    public bool TimeRushSaveExists()
    {
        return File.Exists(pathTimeRush) && File.Exists(pathTimeRushTilemap);
    }

    #endregion

    #region Classic

    public void SaveClassic(SaveClassic data)
    {
        SaveTilemap(pathClassicTilemap);
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(pathClassic, json);
        Debug.Log($"[SaveClassic] Saved data:\n{json}");
    }

    public SaveClassic LoadClassic(Tilemap map)
    {
        LoadTilemap(map, pathClassicTilemap);
        if (!File.Exists(pathClassic))
        {
            Debug.LogWarning("[LoadClassic] No save file found.");
            return null;
        }

        string json = File.ReadAllText(pathClassic);
        Debug.Log($"[LoadClassic] Loaded data:\n{json}");
        return JsonUtility.FromJson<SaveClassic>(json);
    }

    public bool ClassicSaveExists()
    {
        return File.Exists(pathClassic) && File.Exists(pathClassicTilemap);
    }

    #endregion

    #region Check All Saves

    public void CheckAllSavesAndToggleButtons()
    {
        bool marathon = MarathonSaveExists();
        bool timerush = TimeRushSaveExists();
        bool classic = ClassicSaveExists();

        merathonContinue.interactable = marathon;
        timerushContinue.interactable = timerush;
        classicContinue.interactable = classic;

        merathonText.text = marathon
            ? "Would you like to continue your saved game in progress, or start a new game?"
            : "No saved game found. Start a new game?";

        timerushText.text = timerush
            ? "Would you like to continue your saved game in progress, or start a new game?"
            : "No saved game found. Start a new game?";

        classicText.text = classic
            ? "Would you like to continue your saved game in progress, or start a new game?"
            : "No saved game found. Start a new game?";
    }

    public void DeleteExistingFile(GameType gameType)
    {
        switch (gameType)
        {
            case GameType.Marathon:
                if (MarathonSaveExists())
                {
                    File.Delete(pathMarathon);
                    File.Delete(pathMarathonTilemap);
                }
                break;

            case GameType.TimeRush:
                if (TimeRushSaveExists())
                {
                    File.Delete(pathTimeRush);
                    File.Delete(pathTimeRushTilemap);
                }
                break;

            case GameType.Classic:
                if (ClassicSaveExists())
                {
                    File.Delete(pathClassic);
                    File.Delete(pathClassicTilemap);
                }
                break;
        }

        CheckAllSavesAndToggleButtons();
    }

    #endregion
}

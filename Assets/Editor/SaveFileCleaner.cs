using UnityEditor;
using UnityEngine;
using System.IO;

public class SaveFileCleaner : EditorWindow
{
    [MenuItem("Tools/Tetris/Delete Save Files")]
    public static void ShowWindow()
    {
        GetWindow<SaveFileCleaner>("Delete Save Files");
    }

    private void OnGUI()
    {
        GUILayout.Label("Tetris Save File Cleaner", EditorStyles.boldLabel);
        GUILayout.Space(10);

        if (GUILayout.Button("Delete Marathon Save"))
        {
            DeleteFile("tetris_marathon.json");
            DeleteFile("tilemap_marathon.json");
        }

        if (GUILayout.Button("Delete Time Rush Save"))
        {
            DeleteFile("tetris_timerush.json");
            DeleteFile("tilemap_timerush.json");
        }

        if (GUILayout.Button("Delete Classic Save"))
        {
            DeleteFile("tetris_classic.json");
            DeleteFile("tilemap_classic.json");
        }

        if (GUILayout.Button("Delete All Saves"))
        {
            DeleteFile("tetris_marathon.json");
            DeleteFile("tilemap_marathon.json");
            DeleteFile("tetris_timerush.json");
            DeleteFile("tilemap_timerush.json");
            DeleteFile("tetris_classic.json");
            DeleteFile("tilemap_classic.json");
        }
    }

    private void DeleteFile(string fileName)
    {
        string path = Path.Combine(Application.persistentDataPath, fileName);
        if (File.Exists(path))
        {
            File.Delete(path);
            Debug.Log($"Deleted: {fileName}");
        }
        else
        {
            Debug.LogWarning($"{fileName} not found.");
        }
    }
}

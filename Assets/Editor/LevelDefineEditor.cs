using UnityEditor;
using UnityEngine;
using Unity.EditorCoroutines.Editor;
using System.Collections.Generic;

[CustomEditor(typeof(LevelDefine))]
public class LevelDefineEditor : Editor
{
    private SerializedProperty levelDetailsList;
    private Dictionary<int, float> foldoutHeights = new Dictionary<int, float>();
    private float animationSpeed = 5f;

    private void OnEnable()
    {
        levelDetailsList = serializedObject.FindProperty("LevelDetails");

        for (int i = 0; i < levelDetailsList.arraySize; i++)
        {
            if (!foldoutHeights.ContainsKey(i))
                foldoutHeights[i] = 0f;
        }
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();
        LevelDefine levelDefine = (LevelDefine)target;

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("🔹 LEVEL CONFIGURATION", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox("Manage game levels dynamically. Click a level to expand or collapse details.", MessageType.Info);
        EditorGUILayout.Space();

        GUIStyle boxStyle = new GUIStyle(EditorStyles.helpBox)
        {
            padding = new RectOffset(10, 10, 5, 5),
            margin = new RectOffset(5, 5, 5, 5),
        };

        GUIStyle headerButtonStyle = new GUIStyle(GUI.skin.button)
        {
            alignment = TextAnchor.MiddleLeft,
            fontStyle = FontStyle.Bold,
            fontSize = 12,
            normal = { textColor = new Color(0.1f, 0.6f, 1f) } // Blue text
        };

        for (int i = 0; i < levelDefine.LevelDetails.Count; i++)
        {
            SerializedProperty level = levelDetailsList.GetArrayElementAtIndex(i);

            SerializedProperty levelNumber = level.FindPropertyRelative("Level");
            SerializedProperty isLocked = level.FindPropertyRelative("IsLocked");
            SerializedProperty levelPrefab = level.FindPropertyRelative("LevelPrefab");
            SerializedProperty targetType = level.FindPropertyRelative("TargetType");
            SerializedProperty linesToDestroy = level.FindPropertyRelative("LinesToDestroy");
            SerializedProperty scoreToReach = level.FindPropertyRelative("ScoreToReach");
            SerializedProperty gameMode = level.FindPropertyRelative("GameMode");
            SerializedProperty timeLimit = level.FindPropertyRelative("TimeLimit");
            SerializedProperty moveLimit = level.FindPropertyRelative("MoveLimit");
            SerializedProperty coinValue = level.FindPropertyRelative("CoinValue");


            EditorGUILayout.BeginVertical(boxStyle);

            // Expand/Collapse Button with Animation
            if (GUILayout.Button($"🟦 LEVEL {levelNumber.intValue}", headerButtonStyle, GUILayout.Height(22)))
            {
                EditorCoroutineUtility.StartCoroutineOwnerless(AnimateFoldout(i));
            }

            float targetHeight = foldoutHeights.ContainsKey(i) ? foldoutHeights[i] : 0f;
            if (targetHeight > 0f)
            {
                EditorGUILayout.Space();
                EditorGUI.indentLevel++;

                EditorGUILayout.BeginFadeGroup(targetHeight);
                EditorGUILayout.LabelField("🔹 Basic Settings", EditorStyles.boldLabel);
                levelNumber.intValue = EditorGUILayout.IntField("Level Number", levelNumber.intValue);
                coinValue.intValue = EditorGUILayout.IntField("🪙 Coin Reward", coinValue.intValue);
                isLocked.boolValue = EditorGUILayout.Toggle("🔒 Is Locked", isLocked.boolValue);
                levelPrefab.objectReferenceValue = (GameObject)EditorGUILayout.ObjectField("📦 Level Prefab", levelPrefab.objectReferenceValue, typeof(GameObject), false);


                EditorGUILayout.Space();
                EditorGUILayout.LabelField("🎯 Target Settings", EditorStyles.boldLabel);
                targetType.enumValueIndex = (int)(LevelTargetType)EditorGUILayout.EnumPopup("🎯 Target Type", (LevelTargetType)targetType.enumValueIndex);

                if ((LevelTargetType)targetType.enumValueIndex == LevelTargetType.LinesOnly || (LevelTargetType)targetType.enumValueIndex == LevelTargetType.Both)
                {
                    linesToDestroy.intValue = EditorGUILayout.IntField("✂ Destroy X Lines", linesToDestroy.intValue);
                }
                if ((LevelTargetType)targetType.enumValueIndex == LevelTargetType.ScoreOnly || (LevelTargetType)targetType.enumValueIndex == LevelTargetType.Both)
                {
                    scoreToReach.intValue = EditorGUILayout.IntField("📊 Reach X Score", scoreToReach.intValue);
                }

                EditorGUILayout.Space();
                EditorGUILayout.LabelField("🎮 Game Mode Settings", EditorStyles.boldLabel);
                gameMode.enumValueIndex = (int)(GameMode)EditorGUILayout.EnumPopup("🎮 Game Mode", (GameMode)gameMode.enumValueIndex);

                if ((GameMode)gameMode.enumValueIndex == GameMode.TimeRush)
                {
                    timeLimit.intValue = EditorGUILayout.IntField("⏳ Time Limit (Seconds)", timeLimit.intValue);
                }
                else if ((GameMode)gameMode.enumValueIndex == GameMode.Classic)
                {
                    moveLimit.intValue = EditorGUILayout.IntField("🎲 Move Limit", moveLimit.intValue);
                }

                EditorGUILayout.Space();
                EditorGUILayout.BeginHorizontal();
                GUILayout.FlexibleSpace();
                if (GUILayout.Button("❌ Remove Level", GUILayout.Width(120), GUILayout.Height(20)))
                {
                    levelDefine.LevelDetails.RemoveAt(i);
                    foldoutHeights.Remove(i);
                    break;
                }
                GUILayout.FlexibleSpace();
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.Space();
                EditorGUI.indentLevel--;
                EditorGUILayout.EndFadeGroup();
            }

            EditorGUILayout.EndVertical();
            EditorGUILayout.Space();
        }

        EditorGUILayout.Space();
        GUI.backgroundColor = Color.green;
        if (GUILayout.Button("➕ Add New Level", GUILayout.Height(30)))
        {
            levelDefine.LevelDetails.Add(new LevelDetails());
            foldoutHeights[levelDefine.LevelDetails.Count - 1] = 0f;
        }
        GUI.backgroundColor = Color.white;

        serializedObject.ApplyModifiedProperties();
    }

    private System.Collections.IEnumerator AnimateFoldout(int index)
    {
        float targetValue = (foldoutHeights.ContainsKey(index) && foldoutHeights[index] > 0f) ? 0f : 1f;
        float current = foldoutHeights.ContainsKey(index) ? foldoutHeights[index] : 0f;

        while (Mathf.Abs(current - targetValue) > 0.01f)
        {
            current = Mathf.Lerp(current, targetValue, Time.deltaTime * animationSpeed);
            foldoutHeights[index] = current;
            yield return null;
        }

        foldoutHeights[index] = targetValue;
    }
}

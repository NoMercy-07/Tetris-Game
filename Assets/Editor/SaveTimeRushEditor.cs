using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(TilemapSaveData))]
public class SaveTimeRushEditor : Editor
{
    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        SerializedProperty targetTypeProp = serializedObject.FindProperty("timeRushData.targetType");
        EditorGUILayout.PropertyField(targetTypeProp);

        SerializedProperty levelProp = serializedObject.FindProperty("timeRushData.Level");
        EditorGUILayout.PropertyField(levelProp);

        LevelTargetType type = (LevelTargetType)targetTypeProp.enumValueIndex;

        switch (type)
        {
            case LevelTargetType.ScoreOnly:
                EditorGUILayout.PropertyField(serializedObject.FindProperty("timeRushData.ScoreTarget"));
                break;
            case LevelTargetType.LinesOnly:
                EditorGUILayout.PropertyField(serializedObject.FindProperty("timeRushData.LineTarget"));
                break;
            case LevelTargetType.Both:
                EditorGUILayout.PropertyField(serializedObject.FindProperty("timeRushData.ScoreTarget"));
                EditorGUILayout.PropertyField(serializedObject.FindProperty("timeRushData.LineTarget"));
                break;
        }

        serializedObject.ApplyModifiedProperties();
    }
}

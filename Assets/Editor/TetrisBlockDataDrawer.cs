#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(TetrisBlockData))]
public class TetrisBlockDataDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        SerializedObject parentObject = property.serializedObject;
        SerializedProperty selectedTypeProperty = parentObject.FindProperty("selectedType");

        if (selectedTypeProperty == null)
        {
            EditorGUI.LabelField(position, "Error: Could not find selectedType.");
            return;
        }

        TetrisType selectedType = (TetrisType)selectedTypeProperty.enumValueIndex;
 
        EditorGUI.BeginProperty(position, label, property);

        switch (selectedType)
        {
            case TetrisType.Tetromino:
                EditorGUI.PropertyField(position, property.FindPropertyRelative("TetrominoBlock"), label);
                break;
            case TetrisType.Pentomino:
                EditorGUI.PropertyField(position, property.FindPropertyRelative("PentominoBlock"), label);
                break;
            case TetrisType.Hexomino:
                EditorGUI.PropertyField(position, property.FindPropertyRelative("HexominoBlock"), label);
                break;
        }

        EditorGUI.EndProperty();
    }
}
#endif
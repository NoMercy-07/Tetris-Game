using UnityEngine;
using UnityEditor;
using System;

[CustomPropertyDrawer(typeof(PanelData))]
[CustomPropertyDrawer(typeof(PopupData))]
public class UIDataDrawer : PropertyDrawer
{
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        SerializedProperty enumProp = property.FindPropertyRelative("panelType") ?? property.FindPropertyRelative("popupType");

        string enumName = enumProp != null && enumProp.enumDisplayNames.Length > enumProp.enumValueIndex
            ? enumProp.enumDisplayNames[enumProp.enumValueIndex]
            : "Unknown";

        label.text = enumName;

        EditorGUI.BeginProperty(position, label, property);
        Rect foldoutRect = new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight);
        property.isExpanded = EditorGUI.Foldout(foldoutRect, property.isExpanded, label, true);

        if (property.isExpanded)
        {
            EditorGUI.indentLevel++;
            if (enumProp != null)
            {
                EditorGUI.PropertyField(
                    new Rect(position.x, position.y + 18, position.width, EditorGUIUtility.singleLineHeight),
                    enumProp);
            }

            EditorGUI.PropertyField(
                new Rect(position.x, position.y + 36, position.width, EditorGUIUtility.singleLineHeight),
                property.FindPropertyRelative("panelObject") ?? property.FindPropertyRelative("popupObject"));
            EditorGUI.indentLevel--;
        }

        EditorGUI.EndProperty();
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        return property.isExpanded ? EditorGUIUtility.singleLineHeight * 3 : EditorGUIUtility.singleLineHeight;
    }
}  

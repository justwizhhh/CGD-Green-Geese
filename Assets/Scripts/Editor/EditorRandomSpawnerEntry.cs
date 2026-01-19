using UnityEngine;
using UnityEditor;

[CustomPropertyDrawer(typeof(RandomSpawnerEntry))]
public class EditorRandomSpawnerEntry : PropertyDrawer
{
    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        return EditorGUIUtility.singleLineHeight * 2 + EditorGUIUtility.standardVerticalSpacing * 4;
    }
    
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        var objectProperty = property.FindPropertyRelative("Object");
        var duplicatesProperty = property.FindPropertyRelative("Duplicates");

        float lineHeight = EditorGUIUtility.singleLineHeight;
        float spacing = EditorGUIUtility.standardVerticalSpacing;
        GUIContent objectGUI = new GUIContent("Object Prefab", "The prefab node object to spawn in the scene.");
        GUIContent duplicatesGUI = new GUIContent("Object Duplicates", "The number of duplicates of this prefab node that should be pooled, for the spawner to activate later.");

        position.height = lineHeight;

        EditorGUI.PropertyField(position, objectProperty, objectGUI);
        position.y += lineHeight + spacing;
        EditorGUI.PropertyField(position, duplicatesProperty, duplicatesGUI);
        position.y += lineHeight + spacing;

        EditorGUI.EndProperty();
    }
}

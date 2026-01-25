using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(DamageTrigger))]
public class DamageTriggerEditor : Editor
{
    SerializedProperty m_isDirKnockback;
    SerializedProperty m_dirKnockback;

    private void OnEnable()
    {
        m_isDirKnockback = serializedObject.FindProperty("IsDirectionalKnockback");
        m_dirKnockback = serializedObject.FindProperty("DirectionalKnockback");
    }

    public override void OnInspectorGUI()
    {
        EditorGUI.BeginChangeCheck();
        EditorGUILayout.PropertyField(m_isDirKnockback);
        if (m_isDirKnockback.boolValue)
        {
            EditorGUILayout.PropertyField(m_dirKnockback);
        }

        EditorGUI.EndChangeCheck();
        serializedObject.ApplyModifiedProperties();

        base.OnInspectorGUI();
    }
}

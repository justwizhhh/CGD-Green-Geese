using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Tredmill))]
public class JumpPadEditor : Editor
{
    Tredmill tredmill;

    SerializedProperty m_TurnsOnOff;
    SerializedProperty m_repeatRate;

    private void OnEnable()
    {
        tredmill = (Tredmill)target;

        m_TurnsOnOff = serializedObject.FindProperty("TurnsOnOff");
        m_repeatRate = serializedObject.FindProperty("repeatRate");

    }

    public override void OnInspectorGUI()
    {
        EditorGUI.BeginChangeCheck();
        GUIContent SpeedDropDown = new GUIContent("Speed");
        tredmill.SpeedIndex = EditorGUILayout.Popup(SpeedDropDown, tredmill.SpeedIndex, tredmill.Speed);
        EditorGUI.EndChangeCheck();

        base.OnInspectorGUI();

        EditorGUI.BeginChangeCheck();

        if (m_TurnsOnOff.boolValue == true)
        {
            EditorGUILayout.PropertyField(m_repeatRate);
        }

        EditorGUI.EndChangeCheck();

        serializedObject.ApplyModifiedProperties();
    }
}

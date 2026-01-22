using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Tredmill))]
public class JumpPadEditor : Editor
{
    Tredmill tredmill;

    private string[] Speed = new string[] { "Fast", "Medium", "Slow" };

    private string[] Direction = new string[] { "North", "East", "South", "West" };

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
        tredmill.SpeedIndex = EditorGUILayout.Popup("Speed", tredmill.SpeedIndex, Speed);

        tredmill.DirectionIndex = EditorGUILayout.Popup("Direction", tredmill.DirectionIndex, Direction);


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

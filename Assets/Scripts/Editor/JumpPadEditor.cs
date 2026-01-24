using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Tredmill))]
public class JumpPadEditor : Editor
{
    Tredmill tredmill;

    private string[] Speed = new string[] { "Fast", "Medium", "Slow" };

    private string[] Direction = new string[] { "North", "East", "South", "West" };

    SerializedProperty m_isJumpPad;
    SerializedProperty m_TurnsOnOff;
    SerializedProperty m_repeatRate;
    SerializedProperty m_material;

    private void OnEnable()
    {
        tredmill = (Tredmill)target;

        m_isJumpPad = serializedObject.FindProperty("isJumpPad");
        m_material = serializedObject.FindProperty("material");
        m_TurnsOnOff = serializedObject.FindProperty("TurnsOnOff");
        m_repeatRate = serializedObject.FindProperty("repeatRate");

    }

    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        if (!m_isJumpPad.boolValue)
        {

            tredmill.SpeedIndex = EditorGUILayout.Popup("Speed", tredmill.SpeedIndex, Speed);

            tredmill.DirectionIndex = EditorGUILayout.Popup("Direction", tredmill.DirectionIndex, Direction);

            EditorGUILayout.PropertyField(m_material);

        }
        EditorGUI.BeginChangeCheck();

        if (m_TurnsOnOff.boolValue == true)
        {
            EditorGUILayout.PropertyField(m_repeatRate);
        }

        EditorGUI.EndChangeCheck();

        serializedObject.ApplyModifiedProperties();
    }
}

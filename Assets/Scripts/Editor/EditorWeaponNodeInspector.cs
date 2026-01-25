using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(BasePlayerAttackNode), true)]
public class EditorWeaponNodeInspector : Editor
{
    SerializedProperty m_isDirKnockback;
    SerializedProperty m_dirKnockback;

    private void OnEnable()
    {
        m_isDirKnockback = serializedObject.FindProperty("isDirKnockback");
        m_dirKnockback = serializedObject.FindProperty("dirKnockback");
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

        BasePlayerAttackNode node = (BasePlayerAttackNode)target;

        DrawDefaultInspector(); // draws fields in child classes

        // Make sure triggers are current. probably bad for performance doing this per inspector update but whatever
        node.RefreshTriggers();
        serializedObject.Update();

        EditorGUILayout.Space(6);
        {
            GUILayout.BeginHorizontal();
            GUILayout.Space(40);
            Color normalBG = GUI.backgroundColor;
            GUI.backgroundColor = Color.rebeccaPurple;

            if (GUILayout.Button("Preview Snappable Positions", GUILayout.Height(50)))
            {
                EditorNodePlacer.ShowWindow(node);
            }

            GUI.backgroundColor = normalBG;
            GUILayout.Space(40);
            GUILayout.EndHorizontal();
        }

        EditorGUILayout.Space(6);

        EditorGUILayout.LabelField("Child Damage Triggers", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        foreach (var trigger in node.damage_triggers)
        {
            if (trigger == null) continue;

            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.LabelField(trigger.name, EditorStyles.boldLabel);

            trigger.damage = EditorGUILayout.FloatField("Damage", trigger.damage);

            trigger.knockback = EditorGUILayout.FloatField("Knockback", trigger.knockback);


            DrawFMODEvent(trigger, "On Hit SFX");

            if (GUILayout.Button("Highlight Hitbox"))
            {
                DisableAllOtherHighlights(node);
                trigger.canAttack = !trigger.canAttack;
            }


            EditorGUILayout.EndVertical();
            EditorGUILayout.Space();
        }

        serializedObject.ApplyModifiedProperties();


        if (GUILayout.Button("Disable Highlight"))
        {
            DisableAllOtherHighlights(node);
        }

    }

    void DisableAllOtherHighlights(BasePlayerAttackNode node) 
    {
        foreach(DamageTrigger trigger in node.damage_triggers) 
        {
            trigger.canAttack = false;
        }
    }


    void DrawFMODEvent(DamageTrigger trigger, string label)
    {
        // I have no clue how this works.
        // Googling it FMOD says it's doesn't work without using a seperate scriptable object
        // I asked chatgpt as a joke and it made this function which just works
        // I still don't get SerializedObjects dammit
        SerializedObject so = new SerializedObject(trigger);
        SerializedProperty prop = so.FindProperty("impactEvent");
        EditorGUILayout.PropertyField(prop, new GUIContent(label));
        so.ApplyModifiedProperties();
    }
}

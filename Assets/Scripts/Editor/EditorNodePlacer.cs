using UnityEngine;
using UnityEditor;
public class EditorNodePlacer : EditorWindow
{
    [SerializeField]
    private GameObject _dummyPlayerPrefab;

    private BasePlayerAttackNode baseNode;
    private GameObject _dummyPlayer;
    private WeaponEditorAttachPoint _currentAttachPreview = WeaponEditorAttachPoint.Weapon1;
    private Vector3 previous_position;
    private Quaternion previous_rotation;

    public enum WeaponEditorAttachPoint
    {
        Weapon1 = 1,        // Left-side attack node
        Weapon2 = 2,        // Right-side attack node
        Weapon3 = 3         // Top-side attack node
    }

    public static void ShowWindow(BasePlayerAttackNode node)
    {
        // Show existing window instance. If one doesn't exist, make one.
        EditorNodePlacer window = EditorWindow.GetWindow<EditorNodePlacer>("Weapon Node Previewer");
        window.baseNode = node;
        window.previous_position = node.transform.position;
        window.previous_rotation = node.transform.rotation;
        window.SpawnDummyPlayer(node.transform.position);
    }

    void OnGUI()
    {
        using (var l = new EditorGUILayout.HorizontalScope())
        {
            GUILayout.FlexibleSpace();
            GUILayout.Label($"Editor Weapon Node Preview");
            GUILayout.FlexibleSpace();
        }

        _currentAttachPreview = (WeaponEditorAttachPoint)EditorGUILayout.EnumPopup("Current Preview", _currentAttachPreview);

        {
            EditorGUILayout.BeginVertical("box");

            // Editable fields
            NodeOffsetData offsetData = baseNode.GetNodeOffsetData((AttachNodeManager.AttachPoint)_currentAttachPreview);
            offsetData.position_offset = EditorGUILayout.Vector3Field("Position Offset", offsetData.position_offset);
            offsetData.rotation_offset = EditorGUILayout.Vector3Field("Rotation Offset", offsetData.rotation_offset);

            baseNode.SetNodeOffsetData((AttachNodeManager.AttachPoint)_currentAttachPreview, offsetData);
            UnityEditor.EditorUtility.SetDirty(baseNode);

            EditorGUILayout.EndVertical();
        }
    }

    private void Update()
    {
        if (_dummyPlayer == null || baseNode == null)
        {
            this.Close();
            return;
        }

        Transform targetTransform = _dummyPlayer.GetComponentInChildren<AttachNodeManager>().attackAttachPoints[(int)_currentAttachPreview];

        NodeOffsetData offsetData = baseNode.GetNodeOffsetData((AttachNodeManager.AttachPoint)_currentAttachPreview);
        baseNode.transform.position = targetTransform.TransformPoint(offsetData.position_offset);
        baseNode.transform.rotation = targetTransform.rotation * Quaternion.Euler(offsetData.rotation_offset);
    }

    private void OnDestroy()
    {
        // Remove dummy player preview if exiting node placer UI
        DestroyImmediate(_dummyPlayer);
        if (baseNode != null) 
        {
            // Return node to original position before preview
            baseNode.transform.position = previous_position;
            baseNode.transform.rotation = previous_rotation;
        }
    }

    private void SpawnDummyPlayer(Vector3 position)
    {
        DestroyImmediate(_dummyPlayer);
        _dummyPlayer = Instantiate(_dummyPlayerPrefab, position, Quaternion.identity);
        _dummyPlayer.name = "DummyPlayer";
        _dummyPlayer.hideFlags = HideFlags.HideAndDontSave;
    }
}

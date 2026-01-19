using UnityEngine;

[CreateAssetMenu(menuName = "GreenGeese/NodeDescription", fileName = "NewNodeDescription")]
public class DescriptionData : ScriptableObject
{
    public enum NodeType
    {
        Weapon = 0,
        Movement = 1,
        Base = 2
    }

    public string node_name;
    [TextArea]
    public string node_description;
    public NodeType node_type;

    public float node_stat;
}

using UnityEngine;
using System.Collections.Generic;
using System.Linq.Expressions;
using UnityEngine.Rendering;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine.Windows.Speech;
public class AttachNodeManager : MonoBehaviour
{
    public enum AttachPoint 
    {
        Movement,
        Weapon1,
        Weapon2,
        Weapon3,
        Weapon4
    }

    public Dictionary<AttachPoint, BasePlayerNode> _attachedNodes = new Dictionary<AttachPoint, BasePlayerNode>();

    [SerializeField] private Transform movementAttachPoint;
    [SerializeField] private Transform[] attackAttachPoints;
    [SerializeField] private float pickupRadius;
    [SerializeField] private LayerMask pickupMask;
    [SerializeField] private GameObject weaponPickupUIPrefab;
    [SerializeField] private GameObject movementPickupUIPrefab;
    [SerializeField] private GameObject bodyUIPrefab;
    [SerializeField] private GameObject descriptionUIPrefab;

    //Individual UIs for each implementation
    private GameObject bodyUI;
    private GameObject movementUI;
    private GameObject weaponUI;

    private GameObject descriptionUI;
    

    private void Start()
    {
        descriptionUI = Instantiate(descriptionUIPrefab);

        CheckForStartingParts(movementAttachPoint, AttachPoint.Movement);
        CheckForStartingParts(attackAttachPoints[0], AttachPoint.Weapon1);
        CheckForStartingParts(attackAttachPoints[1], AttachPoint.Weapon2);
        CheckForStartingParts(attackAttachPoints[2], AttachPoint.Weapon3);
      
    }

    private void CheckForStartingParts(Transform part, AttachPoint point) 
    {
        BasePlayerNode node = part.GetComponentInChildren<BasePlayerNode>();
        if (node != null)
        {
            _attachedNodes.Add(point, node);
        }
    }

    private void FixedUpdate()
    {
        DisplayUI();
    }

    private void DisplayUI() 
    {
        System.Tuple<BasePlayerNode, float>[] nodes = CastForClosestNodes();

        foreach (var item in nodes)
        {
            DisplayControllerUI(item.Item1, item.Item2);
        }

        if (nodes.Length > 0)
        {
            DisplayDescriptionUI(nodes[0].Item1);
        }

    }

    private void DisplayDescriptionUI(BasePlayerNode node) 
    {
        Debug.Log($"Closest Node is: {node.gameObject.ToString()}");
    }

    private void DisplayControllerUI(BasePlayerNode node, float distance) 
    {
        Debug.Log(node.gameObject.ToString());
    }

    /// <summary>
    /// Search for all nearby nodes in a radius
    /// </summary>
    /// <returns> SORTED array of nodes & distances in Ascending order</returns>
    private System.Tuple<BasePlayerNode, float>[] CastForClosestNodes() 
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit[] hitObjects = Physics.SphereCastAll(ray, pickupRadius, Mathf.Infinity, pickupMask);

        List<System.Tuple<BasePlayerNode, float>> nearbyPlayerNodes = new List<System.Tuple<BasePlayerNode, float>>();

        foreach (RaycastHit hitObject in hitObjects)
        {
            BasePlayerNode playerNode = hitObject.transform.GetComponentInParent<BasePlayerNode>();
            if (playerNode == null)
                continue;

            nearbyPlayerNodes.Add(new System.Tuple<BasePlayerNode, float>(playerNode, hitObject.distance));
        }

        nearbyPlayerNodes.OrderBy(x => x.Item2);

        return nearbyPlayerNodes.ToArray();
    }
}

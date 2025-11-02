using UnityEngine;
using System.Collections.Generic;
using System.Linq.Expressions;
using UnityEngine.Rendering;
using System.Linq;
using Unity.VisualScripting;
public class AttachNodeManager : MonoBehaviour
{
    [SerializeField] private Transform movementAttachPoint;
    [SerializeField] private Transform[] attackAttachPoints;
    [SerializeField] private float pickupRadius;
    [SerializeField] private LayerMask pickupMask;
    [SerializeField] private GameObject controllerUIPrefab;
    [SerializeField] private GameObject descriptionUIPrefab;

    private HashSet<GameObject> controllerUIPool = new HashSet<GameObject>();
    private GameObject descriptionUI;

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
        
    }

    private void DisplayControllerUI(BasePlayerNode node, float distance) 
    {
        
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

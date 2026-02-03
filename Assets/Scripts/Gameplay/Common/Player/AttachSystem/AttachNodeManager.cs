using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class AttachNodeManager : MonoBehaviour
{
    public enum AttachPoint
    {
        Movement = 4,       // Movement node (at the bottom of the player)
        Weapon0 = 0,
        Weapon1 = 1,        // Left-side attack node
        Weapon2 = 2,        // Right-side attack node
        Weapon3 = 3         // Top-side attack node
    }

    public BasePlayerMovementNode _movement_node
    {
        get
        {
            BasePlayerNode node;
            if (_attachedNodes.TryGetValue(AttachPoint.Movement, out node))
            {
                return (BasePlayerMovementNode)node;
            }
            return null;
        }
    }

    public Dictionary<AttachPoint, BasePlayerNode> _attachedNodes = new Dictionary<AttachPoint, BasePlayerNode>();

    public BasePlayerAttackNode GetWeaponNodes(int number)
    {
        BasePlayerNode node;
        if (_attachedNodes.TryGetValue((AttachPoint)number, out node))
        {
            return (BasePlayerAttackNode)node;
        }
        return null;
    }

    [Header("Attach Points")]
    [SerializeField] public Transform movementAttachPoint;
    [SerializeField] public Transform[] attackAttachPoints;
    [SerializeField] private Transform discardPoint;

    [Space]

    [Header("Pickup Parameters")]
    [SerializeField] private float pickupRadius;
    [SerializeField] private LayerMask pickupMask;
    [SerializeField] private float attachTime = 3;
    [SerializeField] private float fadeTime = 3;
    [SerializeField] private float attachDelayTime;

    [Space]

    [Header("UI Prefabs")]
    [SerializeField] private GameObject weaponPickupUIPrefab;
    [SerializeField] private GameObject movementPickupUIPrefab;
    [SerializeField] private GameObject bodyUIPrefab;
    //[SerializeField] private GameObject descriptionUIPrefab;

    [Space]
    [SerializeField] private Color unequippedNodeColor;
    [SerializeField] private Color equippedNodeColor;

    /// ============ UI VARIABLES ==============

    //Currently selected nodes
    private BasePlayerAttackNode currentAttackNode;
    private BasePlayerBrainNode currentBodyNode;
    private BasePlayerMovementNode currentMovementNode;

    //Individual UIs for each implementation
    private UIControllerAttachPopup bodyUI;
    private UIControllerAttachPopup movementUI;
    private UIControllerAttachPopup weaponUI;
    //private UINodeDescriptionPopup descriptionUI;

    //Counters for attaching each attachment
    private float[] faceButtonAttachValues = new float[4];
    private float bodyAttachValue = 0;
    private float movementAttachValue = 0;

    // Internal
    private int delayedButton = -1;
    private PlayerController playerController;

    private void Awake()
    {
        playerController = GetComponentInParent<PlayerController>();
    }

    private void Start()
    {
        GameObject parent = new GameObject("UI Overlay");

        // Temporary support for DebugGameplayController
        Canvas canvas = null;
        if (GameplayController.instance != null)
        {
            canvas = GameplayController.instance.transform.GetComponentInChildren<Canvas>();
        }
        else
        {
            canvas = DebugGameplayController.instance.transform.GetComponentInChildren<Canvas>();
        }
        parent.transform.parent = canvas.transform;

        // Position is set early to make sure they don't flash on the first frame of loading the game
        bodyUI = Instantiate(bodyUIPrefab, Vector2.one * canvas.pixelRect.width, Quaternion.identity, parent.transform).GetComponent<UIControllerAttachPopup>();
        movementUI = Instantiate(movementPickupUIPrefab, Vector2.one * canvas.pixelRect.width, Quaternion.identity, parent.transform).GetComponent<UIControllerAttachPopup>();
        weaponUI = Instantiate(weaponPickupUIPrefab, Vector2.one * canvas.pixelRect.width, Quaternion.identity, parent.transform).GetComponent<UIControllerAttachPopup>();

        //descriptionUI = Instantiate(descriptionUIPrefab, parent.transform).GetComponent<UINodeDescriptionPopup>();

        DisableAllUI();

        CheckForStartingParts(movementAttachPoint, AttachPoint.Movement);
        CheckForStartingParts(attackAttachPoints[0], AttachPoint.Weapon0);
        CheckForStartingParts(attackAttachPoints[1], AttachPoint.Weapon1);
        CheckForStartingParts(attackAttachPoints[2], AttachPoint.Weapon2);
        CheckForStartingParts(attackAttachPoints[3], AttachPoint.Weapon3);
    }

    private void CheckForStartingParts(Transform part, AttachPoint point)
    {
        BasePlayerNode node = part.GetComponentInChildren<BasePlayerNode>();
        if (node != null)
        {
            _attachedNodes.Add(point, node);
            AttachNode(point, node);
        }
    }

    public void DetachNode(BasePlayerNode node)
    {
        foreach (var (key, value) in _attachedNodes)
        {
            if (value == node)
            {
                DetachNodeFromPoint(key);
                break;
            }
        }
    }

    public void AttachNode(AttachPoint point, BasePlayerNode node) 
    {
        if (node.GetType().IsSubclassOf(typeof(BasePlayerMovementNode))) 
        {
            SwitchMovementNode((BasePlayerMovementNode)node); 
        }
        else if (node.GetType().IsSubclassOf(typeof(BasePlayerAttackNode))) 
        {
            SwitchAttackNode((BasePlayerAttackNode)node, (int)point);
        }
        else 
        {
            Debug.LogError("Unimplemented Node Type!");
        }

    }

    public void DetachNodeFromPoint(AttachPoint point)
    {
        BasePlayerNode oldNode = _attachedNodes[point];
        if (point == AttachPoint.Movement) // If this is a movement node
        {
            oldNode.enabled = false;
            DestroyConfigJoint(oldNode.GetComponent<Rigidbody>());
            oldNode.transform.position = discardPoint.position;
            oldNode.OnNodeDetatch(point);
            _attachedNodes.Remove(AttachPoint.Movement);
        }
        else // If this is a weapon node
        {
            oldNode.enabled = false;
            oldNode.transform.parent = null;
            DestroyConfigJoint(((BasePlayerAttackNode)oldNode).rb);
            oldNode.transform.position = discardPoint.position;
            ((BasePlayerAttackNode)oldNode).AssignOwner(Owner.None);
            oldNode.OnNodeDetatch(point);
            _attachedNodes.Remove(point);
        }
    }

    public void SwitchMovementNode(BasePlayerMovementNode new_node)
    {
        BasePlayerNode oldNode = _attachedNodes[AttachPoint.Movement];
        oldNode.enabled = false;
        oldNode.transform.position = discardPoint.position;
        oldNode.OnNodeDetatch(AttachPoint.Movement);
        _attachedNodes.Remove(AttachPoint.Movement);


        Rigidbody rb = new_node.GetComponent<Rigidbody>();
        if (rb != null)
        {
            Destroy(rb);
        }

        new_node.transform.parent = movementAttachPoint;

        new_node.transform.position = movementAttachPoint.position;
        new_node.transform.rotation = movementAttachPoint.rotation;

        new_node.enabled = true;

        _attachedNodes.Add(AttachPoint.Movement, new_node);
        new_node.OnNodeActive(AttachPoint.Movement);
    }

    // Separate functions were made here incase weapon info needs to be reset when its equipped later down the line?
    public void SwitchAttackNode(BasePlayerAttackNode new_node, int number = 0)
    {
        //DETACH EXISTING!
        BasePlayerAttackNode oldNode = GetWeaponNodes(number);
        if (oldNode != null)
        {
            oldNode.enabled = false;
            oldNode.transform.parent = null;
            DestroyConfigJoint(oldNode.rb);
            oldNode.rb.transform.position = discardPoint.position; // Move rb since weapon parent doesn't move
            oldNode.AssignOwner(Owner.None);
            oldNode.OnNodeDetatch((AttachPoint)number);
            _attachedNodes.Remove((AttachPoint)number);
        }


        new_node.transform.SetParent(attackAttachPoints[number].transform);

        new_node.AssignOwner(playerController._owner);

        NodeOffsetData offsetData = new_node.GetNodeOffsetData((AttachPoint)number);
        new_node.transform.localPosition = offsetData.position_offset;
        new_node.transform.localRotation = offsetData.rotation_offset;

        _attachedNodes.Add((AttachPoint)number, new_node);
        new_node.OnNodeActive((AttachPoint)number);

        // Attach new node
        SetupConfigJoint(new_node, new_node.rb);

        new_node.enabled = true;

        StartCoroutine(DelayAttackNodeInput(number));
    }

    private void SetupConfigJoint(BasePlayerAttackNode new_node, Rigidbody weaponRB)
    {
        ConfigureJointData jointData = new_node.jointData;

        ConfigurableJoint joint = weaponRB.gameObject.AddComponent<ConfigurableJoint>();

        joint.connectedBody = playerController.rb;

        //Copy from Joint Data

        joint.xMotion = jointData.XMotion;
        joint.yMotion = jointData.YMotion;
        joint.zMotion = jointData.ZMotion;

        joint.angularXMotion = jointData.AngularXMotion;
        joint.angularYMotion = jointData.AngularYMotion;
        joint.angularZMotion = jointData.AngularZMotion;

        joint.linearLimit = new SoftJointLimit()
        {
            limit = jointData.XYZLimit
        };

        joint.lowAngularXLimit = new SoftJointLimit()
        {
            limit = -jointData.angularXYZLimit
        };

        joint.highAngularXLimit = new SoftJointLimit()
        {
            limit = jointData.angularXYZLimit
        };

        joint.angularYLimit = new SoftJointLimit()
        {
            limit = jointData.angularXYZLimit
        };

        joint.angularZLimit = new SoftJointLimit()
        {
            limit = jointData.angularXYZLimit
        };

        joint.anchor = Vector3.zero;
        joint.axis = Vector3.right;

        joint.xDrive = jointData.XYZDrive.ToJointDrive();
        joint.yDrive = jointData.XYZDrive.ToJointDrive();
        joint.zDrive = jointData.XYZDrive.ToJointDrive();

        joint.angularXDrive = jointData.rotationalDrive.ToJointDrive();
        joint.angularYZDrive = jointData.rotationalDrive.ToJointDrive();

        joint.connectedMassScale = 0.1f; // Can't set to 0 for reasons

        new_node.physicsDriver = joint;

    }

    private void DestroyConfigJoint(Rigidbody weaponRB) 
    {
        ConfigurableJoint joint = weaponRB.GetComponent<ConfigurableJoint>();
        if (joint != null)
            Destroy(joint);
    }

    private IEnumerator DelayAttackNodeInput(int button)
    {
        delayedButton = button;
        yield return new WaitForSeconds(attachDelayTime);
        delayedButton = -1;
    }

    // ------------------------------------
    //
    // These functions take input values from PlayerController, and passes them to all currently attached nodes on the player
    //
    // ------------------------------------

    public void OnInputMovementAction(bool value)
    {
        if (currentMovementNode != null)
        {
            currentMovementNode.OnAction(value);
        }
    }

    public void OnInputWeapon(int button, bool value)
    {
        if (GetWeaponNodes(button) != null)
        {
            if (button != delayedButton)
            {
                GetWeaponNodes(button).OnAttack(value);
            }
        }
    }

    public void HandleInputWeapons(LocalUser user)
    {
        for (int i = 0; i < 4; i++)
        {
            if (GetWeaponNodes(i) != null)
            {
                InputAttackNode(user.GameplayInput_FaceButtons[i], GetWeaponNodes(i));
            }
        }
    }

    private void InputAttackNode(bool input, BasePlayerAttackNode node)
    {
        node.UpdateInput(input);
    }

    private void FixedUpdate()
    {
        if (playerController.IsActive)
        {
            DisplayUI();
            CheckInputs();
        }
        else
        {
            DisableAllUI();
        }
    }

    private void CheckInputs()
    {
        CheckInputFaceButtons();

        //CheckInputBodyButtons(); // Unused!

        CheckInputMovementButtons();
    }

    private void CheckInputFaceButtons()
    {
        if (!weaponUI.gameObject.activeInHierarchy)
        {
            for (int i = 0; i < 4; i++)
            {
                faceButtonAttachValues[i] -= Time.fixedDeltaTime * (1 / fadeTime);
            }
            return;
        }

        bool[] faceButtons = playerController.user.GameplayInput_FaceButtons;

        for (int i = 0; i < faceButtons.Length; i++)
        {
            if (!attackAttachPoints[i].gameObject.activeInHierarchy)
                continue;

            if (faceButtons[i])
            {
                faceButtonAttachValues[i] += Time.fixedDeltaTime * (1 / attachTime);
            }
            else
            {
                faceButtonAttachValues[i] -= Time.fixedDeltaTime * (1 / fadeTime);
            }

            faceButtonAttachValues[i] = Mathf.Clamp01(faceButtonAttachValues[i]);
            weaponUI.PopulateSliderValue(i, faceButtonAttachValues[i]);

            if (faceButtonAttachValues[i] >= 1)
            {
                for (int x = 0; x < faceButtonAttachValues.Length; x++)
                {
                    faceButtonAttachValues[x] = 0;
                }
                if (currentAttackNode != null)
                    playerController.SwitchAttackNode(currentAttackNode, i);
            }
        }
    }

    private void CheckInputBodyButtons()
    {
        if (!bodyUI.gameObject.activeInHierarchy)
        {
            bodyAttachValue = 0;
            return;
        }

        if (playerController.user.GameplayInput_rightBody &&
            playerController.user.GameplayInput_leftBody)
        {
            bodyAttachValue += Time.fixedDeltaTime * (1 / attachTime);
        }
        else
        {
            bodyAttachValue -= Time.fixedDeltaTime * (1 / fadeTime);
        }

        bodyAttachValue = Mathf.Clamp01(bodyAttachValue);
        bodyUI.PopulateSliderValue(0, bodyAttachValue);
    }

    private void CheckInputMovementButtons()
    {
        if (!movementUI.gameObject.activeInHierarchy)
        {
            movementAttachValue = 0;
            return;
        }

        if (playerController.user.GameplayInput_movementDown)
        {
            movementAttachValue += Time.fixedDeltaTime * (1 / attachTime);
        }
        else
        {
            movementAttachValue -= Time.fixedDeltaTime * (1 / fadeTime);
        }

        movementAttachValue = Mathf.Clamp01(movementAttachValue);
        movementUI.PopulateSliderValue(0, movementAttachValue);

        if (movementAttachValue >= 1)
        {
            movementAttachValue = 0;
            if (currentMovementNode != null)
                playerController.SwitchMovementNode(currentMovementNode);
        }
    }

    // ------------------------------------
    //
    // UI toggle functions
    //
    // ------------------------------------

    private void DisplayUI()
    {
        DisableAllUI();

        System.Tuple<BasePlayerNode, float>[] nodes = CastForClosestNodes();

        foreach (var item in nodes)
        {
            DisplayControllerUI(item.Item1, item.Item2);
        }

        /*
        if (nodes.Length > 0)
        {
            DisplayDescriptionUI(nodes[0].Item1);
        }*/

    }

    private void DisableAllUI()
    {
        bodyUI.gameObject.SetActive(false);
        movementUI.gameObject.SetActive(false);
        weaponUI.gameObject.SetActive(false);
        //descriptionUI.gameObject.SetActive(false);
    }
    /*
    private void DisplayDescriptionUI(BasePlayerNode node)
    {
        //Debug.Log($"Closest Node is: {node.gameObject.ToString()}");
        //DescriptionData nodeData = node.nodeData; // un used

        if (nodeData == null)
        {
            //panic! use fake data
            nodeData = new DescriptionData
            {
                node_name = "ERROR",
                node_description = "THIS IS A BUG. PLEASE REPORT",
                node_stat = 99,
                node_type = DescriptionData.NodeType.Weapon
            };
        }
        descriptionUI.gameObject.SetActive(true);
        descriptionUI.boundObject = node.transform;

        descriptionUI.PopulateUI(nodeData);
    }*/

    private void DisplayControllerUI(BasePlayerNode node, float distance)
    {
        if (node.GetType().IsSubclassOf(typeof(BasePlayerAttackNode)))
        {
            weaponUI.gameObject.SetActive(true);
            weaponUI.AssignCamera(playerController.cam);
            weaponUI.boundObject = node.WorldTransform;
            currentAttackNode = (BasePlayerAttackNode)node;

            // Update the names and colors of the player's currently-attached weapons
            for (int i = 0; i < attackAttachPoints.Length; i++)
            {
                var currentNode = GetWeaponNodes(i);
                if (currentNode != null)
                {
                    weaponUI.SetPopupButtonColor(i, equippedNodeColor);
                    weaponUI.SetPopupText(i, currentNode.GetNodeName());
                }
                else
                {
                    weaponUI.SetPopupButtonColor(i, unequippedNodeColor);
                    weaponUI.SetPopupText(i, "");
                } 
            }

            // Show the name of the node that is about to be attached
            weaponUI.SetNewNodeText(currentAttackNode.GetNodeName());
        }
        else if (node.GetType().IsSubclassOf(typeof(BasePlayerMovementNode)))
        {
            movementUI.gameObject.SetActive(true);
            movementUI.AssignCamera(playerController.cam);
            movementUI.boundObject = node.WorldTransform;
            currentMovementNode = (BasePlayerMovementNode)node;

            if (_movement_node != null)
            {
                movementUI.SetPopupButtonColor(0, equippedNodeColor);
                movementUI.SetPopupText(0, _movement_node.GetNodeName());
            }
            else
            {
                movementUI.SetPopupButtonColor(0, unequippedNodeColor);
                movementUI.SetPopupText(0, "");
            }

            movementUI.SetNewNodeText(currentMovementNode.GetNodeName());
        }
        else if (node.GetType().IsSubclassOf(typeof(BasePlayerBrainNode)))
        {
            bodyUI.gameObject.SetActive(true);
            bodyUI.AssignCamera(playerController.cam);
            bodyUI.boundObject = node.WorldTransform;
            currentBodyNode = (BasePlayerBrainNode)node;
        }
        else
            Debug.Log($"Couldn't find node type: {node.gameObject.ToString()}");
    }

    /// <summary>
    /// Search for all nearby nodes in a radius
    /// </summary>
    /// <returns> SORTED array of nodes & distances in Ascending order</returns>
    private System.Tuple<BasePlayerNode, float>[] CastForClosestNodes()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit[] hitObjects = Physics.SphereCastAll(ray, pickupRadius, pickupRadius, pickupMask);

        //DebugDrawExtensions.DrawWireSphere(ray.origin, pickupRadius, Color.red, 0.01f);

        List<System.Tuple<BasePlayerNode, float>> nearbyPlayerNodes = new List<System.Tuple<BasePlayerNode, float>>();

        foreach (RaycastHit hitObject in hitObjects)
        {
            BasePlayerNode playerNode = hitObject.transform.GetComponentInParent<BasePlayerNode>(true);
            if (playerNode == null)
                continue;
            else if (playerNode.attached)
                continue;

            nearbyPlayerNodes.Add(new System.Tuple<BasePlayerNode, float>(playerNode, hitObject.distance));
        }

        nearbyPlayerNodes.OrderBy(x => x.Item2);

        return nearbyPlayerNodes.ToArray();
    }
}

using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class AttachNodeManager : MonoBehaviour
{
    public GameObject owningPlayer;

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
    [SerializeField] private Transform discardPointBack;
    [SerializeField] private Transform discardPointFront;

    [Space]

    [Header("Pickup Parameters")]
    [SerializeField] private float pickupRadius;
    [SerializeField] private LayerMask pickupMask;
    [SerializeField] private float attachTime = 3;
    [SerializeField] private float fadeTime = 3;
    [SerializeField] private float attachDelayTime;
    public Material nodeCooldownMaterial;

    [Space]
    [SerializeField] private Color SelectedOutlineColour;
    [SerializeField] private Color UnselectedOutlineColour;

    [Space]

    [Header("UI Prefabs")]
    [SerializeField] private GameObject pickUIParentPrefab;
    [SerializeField] private GameObject weaponPickup_NodeUIPrefab;
    [SerializeField] private GameObject weaponPickup_CornerUIPrefab;
    [SerializeField] private GameObject movementPickup_NodeUIPrefab;
    [SerializeField] private GameObject movementPickup_CornerUIPrefab;
    [SerializeField] private GameObject bodyUIPrefab;
    //[SerializeField] private GameObject descriptionUIPrefab;

    [Space]
    [SerializeField] private UnityEngine.Color unequippedNodeColor;
    [SerializeField] private UnityEngine.Color equippedNodeColor;

    /// ============ UI VARIABLES ==============

    // Currently selected nodes
    private BasePlayerAttackNode selectedAttackNode;
    private BasePlayerMovementNode selectedMovementNode;

    // Individual UIs for each implementation
    private UIControllerAttachPopup movementPickupUI;
    private UIControllerAttachPopup weaponPickupUI;
    private UIControllerAttachPopup movementCornerUI;
    private UIControllerAttachPopup weaponCornerUI;
    //private UINodeDescriptionPopup descriptionUI;

    // Counters for attaching each attachment
    private bool[] faceStartPressInRange = new bool[4];
    private float[] faceButtonAttachValues = new float[4];
    private float movementAttachValue = 0;

    // Internal
    private System.Tuple<BasePlayerNode, float>[] closestNodes;
    private bool isInPickUpRange = false;
    private bool isAttachDelayed = false;
    private int delayedButton = -1;
    MaterialPropertyBlock outlineColorBlock;

    private PlayerController playerController;
    private Transform nodeUIAnchor;

    private void Awake()
    {
        playerController = GetComponentInParent<PlayerController>();
    }

    private void Start()
    {
        GameObject parent = Instantiate(pickUIParentPrefab);
        equippedNodeColor = playerController.nodeUIColour;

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
        parent.transform.SetParent(canvas.transform, false);
        Canvas.ForceUpdateCanvases();

        // Find the correct position for player 1/2's corner node pick-up UI to be positioned
        var nodeAnchors = FindObjectsByType<UINodePickupAnchor>(FindObjectsSortMode.None);
        foreach (var nodeAnchor in nodeAnchors)
        {
            if (nodeAnchor.UIOwner == playerController._owner)
            {
                nodeUIAnchor = nodeAnchor.transform;
                break;
            }
        }

        // Create corner node pick-up UI
        // Position is set early to make sure they don't flash on the first frame of loading the game
        movementCornerUI = Instantiate(
            movementPickup_CornerUIPrefab, 
            Vector2.one * canvas.pixelRect.width, 
            Quaternion.identity, 
            parent.transform)
            .GetComponent<UIControllerAttachPopup>();
        weaponCornerUI = Instantiate(
            weaponPickup_CornerUIPrefab, 
            Vector2.one * canvas.pixelRect.width, 
            Quaternion.identity, 
            parent.transform)
            .GetComponent<UIControllerAttachPopup>();

        if (!playerController.movementAbility) 
        {
            movementCornerUI.gameObject.SetActive(false);
        }

        // Create node-position-specific pick-up UI
        movementPickupUI = Instantiate(
            movementPickup_NodeUIPrefab, 
            Vector2.one * canvas.pixelRect.width, 
            Quaternion.identity, 
            parent.transform)
            .GetComponent<UIControllerAttachPopup>();
        weaponPickupUI = Instantiate(
            weaponPickup_NodeUIPrefab, 
            Vector2.one * canvas.pixelRect.width, 
            Quaternion.identity, 
            parent.transform)
            .GetComponent<UIControllerAttachPopup>();
        movementPickupUI.followNodePosition = true;
        weaponPickupUI.followNodePosition = true;

        CheckForStartingParts(movementAttachPoint, AttachPoint.Movement);
        CheckForStartingParts(attackAttachPoints[0], AttachPoint.Weapon0);
        CheckForStartingParts(attackAttachPoints[1], AttachPoint.Weapon1);
        CheckForStartingParts(attackAttachPoints[2], AttachPoint.Weapon2);
        CheckForStartingParts(attackAttachPoints[3], AttachPoint.Weapon3);

        isInPickUpRange = false;
        DisableNodeUI();

        // Colours for corner node UI are set early, since we know there is already a movement node attached
        weaponCornerUI.boundUIObject = nodeUIAnchor;
        for (int i = 0; i < attackAttachPoints.Length; i++)
        {
            weaponCornerUI.SetPopupButtonColor(i, unequippedNodeColor);
        }
        movementCornerUI.boundUIObject = nodeUIAnchor;
        movementCornerUI.SetPopupButtonColor(0, equippedNodeColor);
    }

    private void CheckForStartingParts(Transform part, AttachPoint point)
    {
        BasePlayerNode node = part.GetComponentInChildren<BasePlayerNode>();
        if (node != null)
        {
            AttachNode(point, node, false);
        }
    }

    public void AttachNode(AttachPoint point, BasePlayerNode node, bool disable_old = true)
    {
        if (node.GetType().IsSubclassOf(typeof(BasePlayerMovementNode)))
        {
            SwitchMovementNode((BasePlayerMovementNode)node, disable_old);
        }
        else if (node.GetType().IsSubclassOf(typeof(BasePlayerAttackNode)))
        {
            SwitchAttackNode((BasePlayerAttackNode)node, (int)point, disable_old);
        }
        else
        {
            Debug.LogError("Unimplemented Node Type!");
        }
    }

    public void DetachNode(BasePlayerNode node, bool stay_enable = false)
    {
        foreach (var (key, value) in _attachedNodes)
        {
            if (value == node)
            {
                BasePlayerNode oldNode = _attachedNodes[key];
                DisplayOutline(oldNode, true);
                ChangeOutlineColor(oldNode, false);
                ChangeOutlineColor(node, false);
                StartCoroutine(RemoveMaterialID(oldNode));

                // Detach a movement node
                if (key == AttachPoint.Movement) 
                {
                    oldNode.enabled = stay_enable;
                    oldNode.transform.position = oldNode.DetachBehind ? discardPointBack.position : discardPointFront.position;
                    oldNode.OnNodeDetatch(key);
                    _attachedNodes.Remove(AttachPoint.Movement);
                }
                // Detach a weapon node
                else
                {
                    oldNode.enabled = stay_enable;
                    oldNode.transform.parent = null;
                    oldNode.transform.position = oldNode.DetachBehind ? discardPointBack.position : discardPointFront.position;
                    ((BasePlayerAttackNode)oldNode).AssignOwner(Owner.None);
                    oldNode.OnNodeDetatch(key);
                    _attachedNodes.Remove(key);
                }

                break;
            }
        }
    }
    private IEnumerator UpdateMaterialID(BasePlayerNode node)
    {
        yield return new WaitForSecondsRealtime(0.5f);
        if (node != null)
            playerController.UpdateMaterialID(node.GetComponentsInChildren<MeshRenderer>(true));
    }

    private IEnumerator RemoveMaterialID(BasePlayerNode node) 
    {
        yield return new WaitForSecondsRealtime(0.5f);
        if (node != null)
            playerController.RemoveMaterialID(node.GetComponentsInChildren<MeshRenderer>(true));
    }

    public void SwitchMovementNode(BasePlayerMovementNode new_node, bool disable_old = true)
    {
        DisplayOutline(new_node, false);

        if (_attachedNodes.ContainsKey(AttachPoint.Movement))
        {
            BasePlayerNode oldNode = _attachedNodes[AttachPoint.Movement];
            if (oldNode != null)
            {
                oldNode.enabled = false;
                oldNode.transform.position = oldNode.DetachBehind ? discardPointBack.position : discardPointFront.position;
                StartCoroutine(RemoveMaterialID(oldNode));

                if (disable_old)
                    oldNode.OnNodeDetatch(AttachPoint.Movement);
                _attachedNodes.Remove(AttachPoint.Movement);

                DisplayOutline(oldNode, true);
                ChangeOutlineColor(oldNode, false);
            }
            else
                _attachedNodes.Remove(AttachPoint.Movement);
        }

        new_node.transform.parent = movementAttachPoint;

        new_node.transform.position = movementAttachPoint.position;
        new_node.transform.rotation = movementAttachPoint.rotation;

        StartCoroutine(UpdateMaterialID(new_node));

        new_node.enabled = true;

        _attachedNodes.Add(AttachPoint.Movement, new_node);
        new_node.OnNodeActive(AttachPoint.Movement);

        RefreshUI(true, new_node);
    }

    // Separate functions were made here in case weapon info needs to be reset when its equipped later down the line?
    public void SwitchAttackNode(BasePlayerAttackNode new_node, int number = 0, bool disable_old = true)
    {
        DisplayOutline(new_node, false);

        // Detach existing node
        BasePlayerAttackNode oldNode = GetWeaponNodes(number);
        if (oldNode != null)
        {
            oldNode.transform.parent = null;
            oldNode.transform.position = oldNode.DetachBehind ? discardPointBack.position : discardPointFront.position;
            oldNode.AssignOwner(Owner.None);
            StartCoroutine(RemoveMaterialID(oldNode));
            if (disable_old)
                oldNode.OnNodeDetatch((AttachPoint)number);
            _attachedNodes.Remove((AttachPoint)number);

            DisplayOutline(oldNode, true);
            ChangeOutlineColor(oldNode, false);
        }

        // Attach new node
        new_node.transform.SetParent(attackAttachPoints[number].transform, true);

        new_node.AssignOwner(playerController._owner);
        StartCoroutine(UpdateMaterialID(new_node));
        new_node.OnNodeActive((AttachPoint)number);

        NodeOffsetData offsetData = new_node.GetNodeOffsetData((AttachPoint)number);
        new_node.transform.localPosition = offsetData.position_offset;
        new_node.transform.localRotation = Quaternion.Euler(offsetData.rotation_offset);

        // Reference to player for angle knockback - David
        if (new_node.main_damage_trigger != null)
            new_node.main_damage_trigger.owningPlayer = owningPlayer;

        _attachedNodes.Add((AttachPoint)number, new_node);

        if (!isAttachDelayed)
        {
            StartCoroutine(DelayAttackNodeInput(number));
        }

        RefreshUI(true, new_node);
    }

    private IEnumerator DelayAttackNodeInput(int button)
    {
        delayedButton = button;
        isAttachDelayed = true;
        yield return new WaitForSeconds(attachDelayTime);
        delayedButton = -1;
        isAttachDelayed = false;
    }

    public void RefreshNodes()
    {
        foreach (KeyValuePair<AttachPoint, BasePlayerNode> node in _attachedNodes)
        {
            node.Value.OnNodeActive(node.Key);
        }
    }

    // ------------------------------------
    //
    // These functions take input values from PlayerController, and passes them to all currently attached nodes on the player
    //
    // ------------------------------------

    public void OnInputMovementAction(bool value)
    {
        // Make sure the player is not triggering any movement action if they're trying to attach a new node
        if (_movement_node != null)
        {
            _movement_node.OnAction(value);
        }
    }

    public void OnInputWeapon(int button, bool value)
    {
        if (GameplayController.instance != null)
        {
            if (GameplayController.instance.CurrentGameplayState == GameplayController.GameplayStates.Search
            && isInPickUpRange)
            {
                return;
            }
        }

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
            UpdateUI();
            CheckInputs();
        }
        else
        {
            DisableNodeUI();
        }
    }

    private void CheckInputs()
    {
        CheckInputFaceButtons();

        CheckInputMovementButtons();
    }

    private void CheckInputFaceButtons()
    {
        bool[] faceButtons = playerController.user.GameplayInput_FaceButtons;
        for (int i = 0; i < 4; i++)
        {
            if  (faceButtons[i] == false)
            {
                faceStartPressInRange[i] = true;
            }    
            if (!isInPickUpRange) 
            {
                faceStartPressInRange[i] = false;
            }


            faceButtons[i] = faceButtons[i] && faceStartPressInRange[i];
        }

        if (!isInPickUpRange)
        {
            for (int i = 0; i < 4; i++)
            {
                faceButtonAttachValues[i] = 0;
                weaponPickupUI.PopulateSliderValue(i, faceButtonAttachValues[i]);
            }
        }
        else
        {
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
                weaponPickupUI.PopulateSliderValue(i, faceButtonAttachValues[i]);

                if (faceButtonAttachValues[i] >= 1)
                {
                    for (int x = 0; x < faceButtonAttachValues.Length; x++)
                    {
                        faceButtonAttachValues[x] = 0;
                    }
                    if (selectedAttackNode != null)
                        playerController.SwitchAttackNode(selectedAttackNode, i);
                }
            }
        }
    }

    private void CheckInputMovementButtons()
    {
        if (!isInPickUpRange)
        {
            movementAttachValue = 0;
            movementPickupUI.PopulateSliderValue(0, movementAttachValue);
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
        movementPickupUI.PopulateSliderValue(0, movementAttachValue);

        if (movementAttachValue >= 1)
        {
            movementAttachValue = 0;
            if (selectedMovementNode != null)
                playerController.SwitchMovementNode(selectedMovementNode);
        }
    }

    // ------------------------------------
    //
    // UI toggle functions
    //
    // ------------------------------------

    private void UpdateUI()
    {
        DisableNodeUI();

        closestNodes = CastForClosestNodes();

        selectedAttackNode = null;
        selectedMovementNode = null;
        isInPickUpRange = false;

        foreach (var item in closestNodes)
        {
            DisplayControllerUI(item.Item1);
        }

        // Show the current charge/cooldown progress of an attached node
        for (int i = 0; i < attackAttachPoints.Length; i++)
        {
            var currentNode = GetWeaponNodes(i);
            if (currentNode != null)
            {
                float endTime = currentNode.cooldownStartTime + currentNode.coolDownDuration;
                if (currentNode.cooldownStartTime != 0 && Time.timeSinceLevelLoad < endTime)
                {
                    weaponCornerUI.PopulateSliderValue(i,
                        Mathf.InverseLerp(
                            endTime,
                            currentNode.cooldownStartTime,
                            Time.timeSinceLevelLoad));

                    weaponCornerUI.PlayAnimationBool(i, "Enabled", false);
                }
                else
                {
                    weaponCornerUI.PlayAnimationBool(i, "Enabled", true);

                    float chargeFullTime = currentNode.chargeStartTime + currentNode.chargeDuration;
                    if (currentNode.charge_activated && currentNode.chargeStartTime != 0)
                    {
                        weaponCornerUI.PopulateSliderValue(i,
                            Mathf.InverseLerp(
                                currentNode.chargeStartTime,
                                chargeFullTime,
                                Time.timeSinceLevelLoad));
                    }
                    else
                    {
                        weaponCornerUI.PopulateSliderValue(i, 0);
                    }
                }
            }
        }

        if (_movement_node != null)
        {
            float endTime = _movement_node.cooldownStartTime + _movement_node.ActionCooldownTime;
            if (_movement_node.cooldownStartTime != 0 && Time.timeSinceLevelLoad < endTime)
            {
                movementCornerUI.PopulateSliderValue(0,
                    Mathf.InverseLerp(
                        endTime,
                        _movement_node.cooldownStartTime,
                        Time.timeSinceLevelLoad));

                movementCornerUI.PlayAnimationBool(0, "Enabled", false);
            }
            else
            {
                movementCornerUI.PlayAnimationBool(0, "Enabled", true);

                BaseMovementAction movementAction = _movement_node.GetComponent<BaseMovementAction>();
                if (movementAction == null)
                    movementAction = _movement_node.GetComponentInChildren<BaseMovementAction>();

                if (movementAction != null)
                {
                    float chargeFullTime = _movement_node.chargeStartTime + movementAction.ChargeMaxTime;
                    if (_movement_node.charge_activated && _movement_node.chargeStartTime != 0)
                    {
                        movementCornerUI.PopulateSliderValue(0,
                            Mathf.InverseLerp(
                                _movement_node.chargeStartTime,
                                chargeFullTime,
                                Time.timeSinceLevelLoad));
                    }
                    else
                    {
                        movementCornerUI.PopulateSliderValue(0, 0);
                    }
                }
            }
        }
    }

    private void RefreshUI(bool node_attached, BasePlayerNode new_node)
    {
        if (selectedAttackNode != null)
            ChangeOutlineColor(selectedAttackNode, false);
        if (selectedMovementNode != null)
            ChangeOutlineColor(selectedMovementNode, false);

        if (node_attached)
        {
            isInPickUpRange = false;
            selectedAttackNode = null;
            selectedMovementNode = null;
            
            CheckInputFaceButtons();
            CheckInputMovementButtons();
        }

        // Update the names and colors of the player's currently-attached weapons
        for (int i = 0; i < attackAttachPoints.Length; i++)
        {
            var currentNode = GetWeaponNodes(i);
            if (currentNode == null)
            {
                weaponCornerUI.SetPopupIcon(i, null, Color.white);
                weaponCornerUI.SetPopupButtonColor(i, unequippedNodeColor);
                weaponCornerUI.PopulateSliderValue(i, 0);

                weaponPickupUI.SetPopupButtonColor(i, unequippedNodeColor);
            }
            else
            {
                if (currentNode == new_node)
                {
                    weaponCornerUI.SetPopupButtonColor(i, equippedNodeColor);
                    weaponCornerUI.SetPopupIcon(i, currentNode.NodeIconUI, Color.white);
                    
                    weaponPickupUI.SetPopupButtonColor(i, equippedNodeColor);

                    weaponCornerUI.PlayAnimationTrigger(i, "NewNode");
                }
            }
        }

        if (_movement_node == null)
        {
            movementCornerUI.SetPopupIcon(0, null, Color.white);
            movementCornerUI.SetPopupButtonColor(0, unequippedNodeColor);
            movementCornerUI.PopulateSliderValue(0, 0);

            movementPickupUI.SetPopupButtonColor(0, unequippedNodeColor);
        }
        else
        {
            if (_movement_node == new_node)
            {
                movementCornerUI.SetPopupButtonColor(0, equippedNodeColor);
                movementCornerUI.SetPopupIcon(0, _movement_node.NodeIconUI, Color.white);

                movementPickupUI.SetPopupButtonColor(0, equippedNodeColor);

                movementCornerUI.PlayAnimationTrigger(0, "NewNode");
            }
        }

        if (selectedAttackNode != null)
        {
            weaponPickupUI.SetNewNodeText(selectedAttackNode.GetNodeName());
        }

        if (selectedMovementNode != null)
        {
            movementPickupUI.SetNewNodeText(selectedMovementNode.GetNodeName());
        }
    }

    public void EnableCornerUI()
    {
        weaponCornerUI.gameObject.SetActive(true);
        movementCornerUI.gameObject.SetActive(true);
    }

    public void DisableCornerUI()
    {
        weaponCornerUI.gameObject.SetActive(false);
        movementCornerUI.gameObject.SetActive(false);
    }

    public void DisableNodeUI()
    {
        weaponPickupUI.gameObject.SetActive(false);
        movementPickupUI.gameObject.SetActive(false);

        if (selectedAttackNode != null)
            ChangeOutlineColor(selectedAttackNode, false);
        if (selectedMovementNode != null)
            ChangeOutlineColor(selectedMovementNode, false);
    }

    public void UpdateCameraRef()
    {
        weaponCornerUI.AssignCamera(playerController.cam);
        movementCornerUI.AssignCamera(playerController.cam);
    }

    private void DisplayControllerUI(BasePlayerNode node)
    {
        RefreshUI(false, null);
        isInPickUpRange = true;

        if (node.GetType().IsSubclassOf(typeof(BasePlayerAttackNode)))
        {
            weaponPickupUI.gameObject.SetActive(true);
            weaponPickupUI.AssignCamera(playerController.cam);
            weaponPickupUI.boundUIObject = node.transform;
            selectedAttackNode = (BasePlayerAttackNode)node;
            
            if (!selectedAttackNode.selected)
                ChangeOutlineColor(selectedAttackNode, true);

            // Update the names and colors of the player's currently-attached weapons for node hover-over UI
            for (int i = 0; i < attackAttachPoints.Length; i++)
            {
                var currentNode = GetWeaponNodes(i);
                if (currentNode != null)
                {
                    weaponPickupUI.SetPopupButtonColor(i, equippedNodeColor);
                    //weaponPickupUI.SetPopupText(i, currentNode.GetNodeName());
                }
                else
                {
                    weaponPickupUI.SetPopupButtonColor(i, unequippedNodeColor);
                    //weaponPickupUI.SetPopupText(i, "");
                }
            }

            // Show the name of the node that is about to be attached
            weaponPickupUI.SetNewNodeText(selectedAttackNode.GetNodeName());
        }
        else if (node.GetType().IsSubclassOf(typeof(BasePlayerMovementNode)))
        {
            movementPickupUI.gameObject.SetActive(true);
            movementPickupUI.AssignCamera(playerController.cam);
            movementPickupUI.boundUIObject = node.transform;
            selectedMovementNode = (BasePlayerMovementNode)node;
            if (!selectedMovementNode.selected)
                ChangeOutlineColor(selectedMovementNode, true);

            if (_movement_node != null)
            {
                movementPickupUI.SetPopupButtonColor(0, equippedNodeColor);
                //movementPickupUI.SetPopupText(0, _movement_node.GetNodeName());
            }
            else
            {
                movementPickupUI.SetPopupButtonColor(0, unequippedNodeColor);
                //movementPickupUI.SetPopupText(0, "");
            }

            movementPickupUI.SetNewNodeText(selectedMovementNode.GetNodeName());
        }
        else
            Debug.Log($"Couldn't find node type: {node.gameObject.ToString()}");

    }

    private void DisplayOutline(BasePlayerNode node, bool Display)
    {
        if (node != null)
        {
            var outline = node.GetComponent<Outline>();

            if (outline != null)
            {
                if (Display)
                {
                    outline.ForceEnable();
                }
                else
                {
                    outline.ForceDisable();
                }

                outline.UpdateMaterialProperties();
            }
        }
    }

    private void ChangeOutlineColor(BasePlayerNode node, bool selected)
    {
        if (node != null)
        {
            var outline = node.GetComponent<Outline>();

            if (outline != null)
            {
                outlineColorBlock = new MaterialPropertyBlock();

                outline.OutlineColor = selected ? SelectedOutlineColour : UnselectedOutlineColour;
                foreach (Renderer r in outline.GetComponentsInChildren<Renderer>())
                {
                    r.GetPropertyBlock(outlineColorBlock);
                    outlineColorBlock.SetColor("_OutlineColor", outline.OutlineColor);
                    r.SetPropertyBlock(outlineColorBlock);
                }

                node.selected = selected;
            }
        }
    }

    /// <summary>
    /// Search for all nearby nodes in a radius
    /// </summary>
    /// <returns> SORTED array of nodes & distances in Ascending order</returns>
    private System.Tuple<BasePlayerNode, float>[] CastForClosestNodes()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit[] hitObjects = Physics.SphereCastAll(ray, pickupRadius, pickupRadius, pickupMask);


        List<System.Tuple<BasePlayerNode, float>> nearbyPlayerNodes = new List<System.Tuple<BasePlayerNode, float>>();

        foreach (RaycastHit hitObject in hitObjects)
        {
            BasePlayerNode playerNode = hitObject.transform.GetComponentInParent<BasePlayerNode>();
            if (playerNode == null)
                continue;


            float distance = Vector3.SqrMagnitude(transform.position - hitObject.point);

            if (playerNode.GetComponentInParent<PlayerController>() == null)
                nearbyPlayerNodes.Add(new System.Tuple<BasePlayerNode, float>(playerNode, hitObject.distance));
        }

        nearbyPlayerNodes.OrderBy(x => x.Item2);

        return nearbyPlayerNodes.ToArray();
    }
}

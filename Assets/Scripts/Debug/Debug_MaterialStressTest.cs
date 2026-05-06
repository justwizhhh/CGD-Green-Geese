using System.Collections;
using UnityEngine;

public class Debug_MaterialStressTest : MonoBehaviour
{
    // Performs a stress-test on a node's material array by constantly enabling and disabling its outline

    [SerializeField] private GameObject TestNode;
    [SerializeField] private float SwitchDelay;

    private Outline outline;
    private MaterialPropertyBlock outlineColorBlock;

    private void OnEnable()
    {
        outline = TestNode.GetComponent<Outline>();
        StartCoroutine(SwitchTimer());
    }

    private IEnumerator SwitchTimer()
    {
        while (enabled)
        {
            SwitchOutline(true);
            yield return new WaitForSeconds(SwitchDelay);
            SwitchOutline(false);
            yield return new WaitForSeconds(SwitchDelay);
        }
    }

    private void SwitchOutline(bool on)
    {
        outlineColorBlock = new MaterialPropertyBlock();

        outline.OutlineColor = on ? Color.white : Color.black;
        foreach (Renderer r in outline.GetComponentsInChildren<Renderer>())
        {
            r.GetPropertyBlock(outlineColorBlock);
            outlineColorBlock.SetColor("_OutlineColor", outline.OutlineColor);
            r.SetPropertyBlock(outlineColorBlock);
        }
    }
}

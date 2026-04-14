using UnityEngine;
using UnityEngine.UI;

public class RandomisedUIMask : MonoBehaviour
{
    private void OnEnable()
    {
        GetComponent<RawImage>().uvRect = new Rect(0, Random.Range(0, 0.75f), 1, 0.2f);
        GetComponent<RectTransform>().localScale = new Vector3(1, Mathf.Sign(Random.Range(-1, 1)), 1);
    }
}

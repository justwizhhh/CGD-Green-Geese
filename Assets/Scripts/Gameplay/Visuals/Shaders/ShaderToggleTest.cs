using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class ShaderToggleTest : MonoBehaviour
{
    public Volume Volume;
    public Color Color;

    [Space(10)]
    public float SinLength;
    public float SinAmplitude;

    private ColorAdjustments color_adjustments;

    private void Start()
    {
        Volume.profile.TryGet<ColorAdjustments>(out color_adjustments);
    }

    private void Update()
    {
        color_adjustments.colorFilter.value = Color.Lerp(Color.white, Color, 
            ((Mathf.Sin(Time.time * SinLength) * SinAmplitude) + 1) / 2);
    }
}

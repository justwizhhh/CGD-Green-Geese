using UnityEngine;
using UnityEngine.Rendering.Universal;

public class RendererToggler : MonoBehaviour
{
    public FullScreenPassRendererFeature RendererFeature;
    public bool Enabled;

    private void Start()
    {
        RendererFeature.injectionPoint = Enabled ?
            FullScreenPassRendererFeature.InjectionPoint.BeforeRenderingPostProcessing :
            FullScreenPassRendererFeature.InjectionPoint.BeforeRenderingTransparents;
    }

    private void OnDisable()
    {
#if UNITY_EDITOR
        RendererFeature.injectionPoint = FullScreenPassRendererFeature.InjectionPoint.BeforeRenderingPostProcessing;
#endif
    }
}

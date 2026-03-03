using UnityEngine;
using UnityEngine.Rendering;

public class PlayerSplitScreenTransparency : MonoBehaviour
{
    public int playerID = 0;
    private Camera localCamera;

    private void OnEnable()
    {
        localCamera = GetComponent<Camera>();

        RenderPipelineManager.beginCameraRendering += RenderPipelineManager_beginCameraRendering;
    }

    private void RenderPipelineManager_beginCameraRendering(ScriptableRenderContext arg1, Camera arg2)
    {
        if (localCamera != arg2) 
        {
            return;
        }


        Shader.SetGlobalFloat("_GlobalRenderedPlayerID", playerID);
    }

    private void OnDisable()
    {
        RenderPipelineManager.beginCameraRendering -= RenderPipelineManager_beginCameraRendering;
    }
}

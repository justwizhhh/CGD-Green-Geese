using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class VFXManager : MonoBehaviour
{

    public static VFXManager VFXInstance;


    void Awake()
    {
        if (VFXInstance == null)
        {
            VFXInstance = this;
        }
        else
        {
            Destroy(VFXInstance);
        }
    }

    public void PlayVFX(SO_VFXObject vfx, Vector3 position, Quaternion rotation)
    {
        if (vfx == null)
        {
            Debug.Log("No VFX Object data found");
        }

        var instance = Instantiate(vfx.effect, position, rotation);

        Destroy(instance, vfx.effect_duration);

    }

}

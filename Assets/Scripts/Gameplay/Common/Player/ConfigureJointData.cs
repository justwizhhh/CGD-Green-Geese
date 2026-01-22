using UnityEngine;

[System.Serializable]   
public class ConfigureJointData
{
    public ConfigurableJointMotion XMotion, YMotion, ZMotion;
    public ConfigurableJointMotion AngularXMotion, AngularYMotion, AngularZMotion;

    [Tooltip("Position Limits from 0,0,0 used when the motion is set to LIMITIED")]
    public float XYZLimit;

    [Tooltip("Angular limits only used when the angularMotion is set to LIMITIED")]
    public float angularXYZLimit;

    public BasicJointDrive XYZDrive;
    public BasicJointDrive rotationalDrive;

    public ConfigureJointData() 
    {
        XMotion = ConfigurableJointMotion.Locked;
        YMotion = ConfigurableJointMotion.Locked;
        ZMotion = ConfigurableJointMotion.Locked;

        AngularXMotion = ConfigurableJointMotion.Free;
        AngularYMotion = ConfigurableJointMotion.Free;
        AngularZMotion = ConfigurableJointMotion.Free;
    }
}

[System.Serializable]
public class BasicJointDrive 
{

    public BasicJointDrive() 
    {
        maximumForce = Mathf.Infinity;
        positionSpring = 2400;
        positionDamper = 300;
    }

    public JointDrive ToJointDrive() 
    {
        JointDrive drive = new JointDrive()
        {
            positionDamper = positionDamper,
            positionSpring = positionSpring,
            maximumForce = maximumForce
        };
        return drive;
    }
    //
    // Summary:
    //     Strength of a rubber-band pull toward the defined direction. Only used if mode
    //     includes Position.
    public float positionSpring;
    //
    // Summary:
    //     Resistance strength against the Position Spring. Only used if mode includes Position.
    public float positionDamper;
    //
    // Summary:
    //     Amount of force applied to push the object toward the defined direction.
    public float maximumForce;
}

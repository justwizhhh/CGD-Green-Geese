using UnityEngine;

public class PlayerImpactVFX : MonoBehaviour
{
    [SerializeField] private ParticleSystem damageParticle;
    [SerializeField] private float damageParticleVelocity;
    [SerializeField] private int damageParticleAmount = 10;
    public void OnDamage(Vector3 position, Vector3 direction) 
    {
        ParticleSystem.EmitParams emitParams = new ParticleSystem.EmitParams
        {
            position = position == Vector3.zero ?
                Vector3.zero :
                damageParticle.transform.InverseTransformPoint(position),
            velocity = direction * damageParticleVelocity
        };
        damageParticle.Emit(emitParams, damageParticleAmount);
    }
}

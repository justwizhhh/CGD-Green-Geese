using UnityEngine;

public class GlueGunNode : BaseShooterNode
{
    [Space]
    public int DiagonalProjectileAngle;

    public override void ShootProjectile()
    {
        base.ShootProjectile();

        for (int i = 0; i < 2; i++)
        {
            foreach (BaseProjectile projectile in pooled_projectiles)
            {
                if (!projectile.gameObject.activeSelf)
                {
                    projectile.gameObject.transform.parent = null;
                    projectile.gameObject.transform.position = ProjectileSpawnPosition.position;
                    projectile.gameObject.transform.rotation = ProjectileSpawnPosition.rotation;
                    // Rotate some of the projectiles off to the side
                    projectile.transform.eulerAngles += new Vector3(
                        0, i == 0 ? -DiagonalProjectileAngle : DiagonalProjectileAngle, 0);
                    projectile.damage_trigger._Owner = player._owner;
                    projectile.gameObject.SetActive(true);

                    break;
                }
            }
        }
    }
}

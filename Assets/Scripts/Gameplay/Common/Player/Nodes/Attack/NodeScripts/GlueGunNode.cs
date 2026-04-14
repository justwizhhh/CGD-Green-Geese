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
            foreach (GameObject projectile in pooled_projectiles)
            {
                if (!projectile.activeSelf)
                {
                    projectile.transform.parent = null;
                    projectile.transform.position = ProjectileSpawnPosition.position;
                    projectile.transform.rotation = ProjectileSpawnPosition.rotation;
                    // Rotate some of the projectiles off to the side
                    projectile.transform.eulerAngles += new Vector3(
                        0, i == 0 ? -DiagonalProjectileAngle : DiagonalProjectileAngle, 0);
                    projectile.SetActive(true);

                    break;
                }
            }
        }
    }
}

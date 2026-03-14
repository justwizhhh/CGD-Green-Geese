using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PetrolPumpNode : BasePlayerAttackNode
{
    [Space(10)]
    public GameObject PetrolProjectile;
    public Transform ProjectileSpawnPosition;
    public int ProjectilePoolSize;

    private bool is_in_cooldown;
    private List<GameObject> pooled_projectiles = new List<GameObject>();

    public override void Awake()
    {
        base.Awake();
        for (int i = 0; i < ProjectilePoolSize; i++)
        {
            GameObject new_projectile = Instantiate(PetrolProjectile, transform);
            new_projectile.SetActive(false);
            pooled_projectiles.Add(new_projectile);
        }
    }

    public override void OnAttack(bool input)
    {
        if (input && !IsAttacking)
        {
            if (!is_in_cooldown)
            {
                StartCoroutine("AttackAction");
            }
        }  
    }

    //regular attack action code, set trigger set is attacking wait, set is attacking again and cool down, wait again reset cool down
    IEnumerator AttackAction()
    {
        anim.SetTrigger("Attack");
        IsAttacking = true;
        yield return new WaitForSeconds(attackDuration);
        IsAttacking = false;
        is_in_cooldown = true;
        ActivateCooldownMaterials();
        yield return new WaitForSeconds(coolDownDuration);
        DeactivateCooldownMaterials();
        is_in_cooldown = false;
    }

    // This function is called by the petrol pump animation, when it is ready to fling a projectile out
    public void ShootProjectile()
    {
        // Find a pooled projectile that isn't being used
        foreach (GameObject projectile in pooled_projectiles)
        {
            //when shoot projectile look for not active projectile
            if (!projectile.activeSelf)
            {
                projectile.transform.parent = null;
                projectile.transform.position = ProjectileSpawnPosition.position;
                projectile.transform.rotation = ProjectileSpawnPosition.rotation;
                projectile.SetActive(true);

                break;
            }
        }
    }
}

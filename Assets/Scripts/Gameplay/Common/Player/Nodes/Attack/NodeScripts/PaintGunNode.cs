using NUnit.Framework;
using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class PaintGunNode : BasePlayerAttackNode
{
    /*Idea for paint cannon, does 25 initial damage, and then applies painted affect, which deals  25 damage which heals over time
     means player has to run away to get the health back otherwise they die*/


    public GameObject PaintProjectile;
    public Transform ProjectileSpawnPosition;
    public int ProjectilePoolSize;

    private bool is_in_cool_down;

    private List<GameObject> pooled_projectiles = new List<GameObject>();

    public override void Awake()
    {
        base.Awake();

        for (int i = 0; i  < ProjectilePoolSize; i++)
        {
            GameObject new_projectile = Instantiate(PaintProjectile, transform);

            new_projectile.SetActive(false);
            pooled_projectiles.Add(new_projectile);
        }
    }

    public override void OnAttack(bool input)
    {
        if(input && !IsAttacking && !is_in_cool_down)
        {
            StartCoroutine("AttackAction");
        }
    }

    IEnumerator AttackAction()
    {
        IsAttacking = true;
        ShootProjectile();
        yield return new WaitForSeconds(attackDuration);
        IsAttacking = false;
        is_in_cool_down = true;
        yield return new WaitForSeconds(coolDownDuration);
        is_in_cool_down = false;
    }

    private void ShootProjectile()
    {
        foreach (GameObject projectile in pooled_projectiles)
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

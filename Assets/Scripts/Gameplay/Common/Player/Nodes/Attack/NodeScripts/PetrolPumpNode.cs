using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PetrolPumpNode : BasePlayerAttackNode
{
    [Space(10)]
    public GameObject PetrolProjectile;
    public Transform ProjectileSpawnPosition;
    public int ProjectilePoolSize;

    [SerializeField]
    private float AttackDuration;
    [SerializeField]
    private float CoolDownDuration;

    private bool is_in_cooldown;
    private List<GameObject> pooled_projectiles = new List<GameObject>();

    public override void Awake()
    {
        //on awake make pool of objects to shoot
        base.Awake();
        //loop for number of projectiles in pool
        for (int i = 0; i < ProjectilePoolSize; i++)
        {
            //make new object
            GameObject new_projectile = Instantiate(PetrolProjectile, transform);
            //set not active
            new_projectile.SetActive(false);
            //add new projectiles to array
            pooled_projectiles.Add(new_projectile);
        }
    }

    //when attack button pressed do attack action coroutine
    public override void OnAttack(bool input)
    {
        if (input && !IsAttacking)
        {
            if (!IsAttacking && !is_in_cooldown)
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
        yield return new WaitForSeconds(AttackDuration);
        IsAttacking = false;
        is_in_cooldown = true;
        yield return new WaitForSeconds(CoolDownDuration);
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
                //un parent projectile from transform (not sure why, james please specify)
                projectile.transform.parent = null;
                //set position and rotation of projection
                projectile.transform.position = ProjectileSpawnPosition.position;
                projectile.transform.rotation = ProjectileSpawnPosition.rotation;
                //set projectile to true
                projectile.SetActive(true);

                break;
            }
        }
    }
}

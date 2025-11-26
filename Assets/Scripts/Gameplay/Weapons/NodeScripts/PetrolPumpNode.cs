using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PetrolPumpNode : BasePlayerAttackNode
{
    [Space(10)]
    public GameObject PetrolProjectile;
    public Transform ProjectileSpawnPosition;
    public int ProjectilePoolSize;

    [Space(10)]
    [SerializeField]
    Animator Anim;

    [SerializeField]
    private float AttackDuration;

    private bool is_attacking;
    private List<GameObject> pooled_projectiles = new List<GameObject>();

    private void Awake()
    {
        for (int i = 0; i < ProjectilePoolSize; i++)
        {
            GameObject new_projectile = Instantiate(PetrolProjectile, transform);
            new_projectile.SetActive(false);
            pooled_projectiles.Add(new_projectile);
        }
    }

    public override void OnAttack(bool input)
    {
        //Add functionality for Weapon here
        if (input && !is_attacking)
        {
            StartCoroutine("AttackAction");
        }  
    }

    IEnumerator AttackAction()
    {
        Anim.SetTrigger("Attack");
        is_attacking = true;
        yield return new WaitForSeconds(AttackDuration);
        is_attacking = false;
    }

    // This function is called by the petrol pump animation, when it is ready to fling a projectile out
    public void ShootProjectile()
    {
        // Find a pooled projectile that isn't being used
        foreach (GameObject projectile in pooled_projectiles)
        {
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

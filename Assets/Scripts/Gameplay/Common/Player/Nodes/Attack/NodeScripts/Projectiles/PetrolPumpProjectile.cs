using System.Collections;
using UnityEngine;

public class PetrolPumpProjectile : BaseProjectile
{
    public float PoolSpawnDelayTime;
    public float ConstantPoolSpawnTime;

    private bool is_timer_active = false;
    private float timer;

    public override void OnEnable()
    {
        base.OnEnable();
        StartCoroutine(DelayTimer());
    }

    private IEnumerator DelayTimer()
    {
        yield return new WaitForSeconds(PoolSpawnDelayTime);

        timer = ConstantPoolSpawnTime;
        is_timer_active = true;
    }

    public override void Update()
    {
        base.Update();

        if (is_timer_active)
        {
            timer -= Time.deltaTime;
            if (timer < 0)
            {
                SpawnCollisionPool();
                timer = ConstantPoolSpawnTime;
            }
        }
    }

    private void OnDisable()
    {
        is_timer_active = false;
    }
}

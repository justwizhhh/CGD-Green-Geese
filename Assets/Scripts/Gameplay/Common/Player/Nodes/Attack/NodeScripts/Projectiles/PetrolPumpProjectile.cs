using UnityEngine;

public class PetrolPumpProjectile : BaseProjectile
{
    public float ConstantPoolSpawnTime;

    private float timer;

    public override void OnEnable()
    {
        base.OnEnable();
        timer = ConstantPoolSpawnTime;
    }

    public override void Update()
    {
        base.Update();

        timer -= Time.deltaTime;
        if (timer < 0)
        {
            SpawnCollisionPool();
            timer = ConstantPoolSpawnTime;
        }
    }
}

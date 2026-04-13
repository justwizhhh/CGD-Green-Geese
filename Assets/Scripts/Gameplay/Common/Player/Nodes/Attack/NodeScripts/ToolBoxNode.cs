using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ToolBoxNode : BasePlayerAttackNode
{
    [Space(10)]
    public int DroppablePoolSize;
    public List<GameObject> Droppable = new List<GameObject>();
    public List<RandomSpawnerEntry> Spawnables = new List<RandomSpawnerEntry>();
    public Transform DroppableSpawnPosition;
    public float SpawnForce;
    public float SpawnAngleRange;

    private List<GameObject> PooledDroppables = new List<GameObject>();

    public override void OnNodeActive(AttachNodeManager.AttachPoint pointAttachedTo)
    {
        base.OnNodeActive(pointAttachedTo);
        // Create a new pool of droppables for each scene in the game (separate pools in search/destroy)
        PoolNewDroppables();
    }

    private void PoolNewDroppables()
    {
        //for loop using droppablepoolsize make new droppable and add to array
        PooledDroppables.Clear();
        if (PooledDroppables.Count == 0)
        {
            for (int i = 0; i < DroppablePoolSize; i++)
            {
                //makes new droppable, instantiates it, sets active to false, then adds to pooled dropopables
                GameObject new_droppable = Instantiate(Droppable[Random.Range(0,(Droppable.Count))]);
                if (GameplayController.instance != null)
                {
                    SceneManager.MoveGameObjectToScene(new_droppable.gameObject, GameplayController.instance.GetActiveScene);
                }
                else
                {
                    SceneManager.MoveGameObjectToScene(new_droppable.gameObject, SceneManager.GetActiveScene());
                }

                new_droppable.gameObject.SetActive(false);
                PooledDroppables.Add(new_droppable);
            }
        }
    }

    public override void OnAttack(bool input, bool updateChargeTime)
    {
        if (input && !IsAttacking)
        {
            base.OnAttack(input, updateChargeTime);
            StartCoroutine("AttackWait");
        }
    }

    IEnumerator AttackWait()
    {
        IsAttacking = true;

        //spawn new cog
        SpawnDroppable();
        ActivateCooldownMaterials();
        yield return new WaitForSeconds(coolDownDuration);
        DeactivateCooldownMaterials();
        IsAttacking = false;
    }

    //Called when spawning droppable
    public void SpawnDroppable()
    {
        //find pooled droppable that isnt active
        foreach (GameObject Droppable in PooledDroppables)
        {
            //if not active
            if (!Droppable.gameObject.activeSelf)
            {
                anim.SetTrigger("Attack");
                //make parent equal to null, set position rotation and set droppable to true
                Droppable.transform.parent = null;
                Droppable.transform.position = DroppableSpawnPosition.position;
                Droppable.gameObject.SetActive(true);

                // Apply force to bomb manually
                Droppable.GetComponent<SuddenDeathBomb>().ActivateBomb();
                Rigidbody rb = Droppable.GetComponent<Rigidbody>();
                Vector3 dir = Quaternion.AngleAxis(
                    Random.Range(0f, SpawnAngleRange),
                    Random.onUnitSphere) * transform.up;
                rb.AddForce(dir * SpawnForce, ForceMode.Impulse);

                break;
            }
        }
    }
}

using System;
using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ToolBoxNode : BasePlayerAttackNode
{
    [SerializeField]
    private float coolDownDuration;
    
    [SerializeField]
    public int DroppablePoolSize;
    public GameObject Droppable;
    public Transform DroppableSpawnPosition;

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
                GameObject new_droppable = Instantiate(Droppable);
                if (GameplayController.instance != null)
                {
                    SceneManager.MoveGameObjectToScene(new_droppable, GameplayController.instance.GetActiveScene);
                }
                else
                {
                    SceneManager.MoveGameObjectToScene(new_droppable, SceneManager.GetActiveScene());
                }
                new_droppable.SetActive(false);
                PooledDroppables.Add(new_droppable);
            }
        }
    }

    public override void OnAttack(bool input)
    {
        if (input && !IsAttacking)
            StartCoroutine("AttackWait");
    }

    IEnumerator AttackWait()
    {
        IsAttacking = true;

        //spawn new cog
        SpawnDroppable();
        yield return new WaitForSeconds(coolDownDuration);
        IsAttacking = false;
    }

    //Called when spawning droppable
    public void SpawnDroppable()
    {
        //find pooled droppable that isnt active
        foreach (GameObject Droppable in PooledDroppables)
        {
            //if not active
            if (!Droppable.activeSelf)
            {
                //make parent equal to null, set position rotation and set droppable to true
                Droppable.transform.parent = null;
                Droppable.transform.position = DroppableSpawnPosition.position;
                Droppable.transform.rotation = DroppableSpawnPosition.rotation;
                Droppable.SetActive(true);

                break;
            }
        }
    }
}

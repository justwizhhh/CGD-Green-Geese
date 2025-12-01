using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ToolBoxNode : BasePlayerAttackNode
{
    [SerializeField]
    private float coolDownDuration;
    
    [SerializeField]
    public bool Attacking = false;

    [SerializeField]
    public int DroppablePoolSize;
    public GameObject Droppable;
    public Transform DroppableSpawnPosition;

    private List<GameObject> PooledDroppables = new List<GameObject>();

    private void Awake()
    {
        //for loop using droppablepoolsize make new droppable and add to array
        for (int i = 0; i < DroppablePoolSize; i++)
        {
            //makes new droppable, instantiates it, sets active to false, then adds to pooled dropopables
            GameObject new_droppable = Instantiate(Droppable, transform);
            new_droppable.SetActive(false);
            PooledDroppables.Add(new_droppable);
        }
    }

    public override void OnAttack(bool input)
    {
        if (input && !Attacking)
            StartCoroutine("AttackWait");
    }

    IEnumerator AttackWait()
    {
        Attacking = true;

        //spawn new cog
        SpawnDroppable();
        yield return new WaitForSeconds(coolDownDuration);
        Attacking = false;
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

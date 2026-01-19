using UnityEngine;

public class BaseMoveVFX : MonoBehaviour
{
    [SerializeField] private TrailRenderer[] trackMarks = new TrailRenderer[2];
    private bool on;
    
   



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        
       
       
        
    }

    private void Vfx()
    {
        if (on == true)
        {
            ToggleMarks(true);
        }
        else 
        {
            ToggleMarks(false);
        }
    }


    private void ToggleMarks(bool toggle)
    {
        foreach (var trackMark in trackMarks)
        {
            trackMark.emitting = toggle;
        }
    }

    private void Update()
    {


        //Just for early testing
        if (Input.GetKeyDown(KeyCode.Space))
        {
            on = !on;
        }


        Vfx();
    }

}

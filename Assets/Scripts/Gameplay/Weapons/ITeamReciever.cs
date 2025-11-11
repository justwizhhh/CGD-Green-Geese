using UnityEngine;

public interface ITeamReciever
{
    public Owner _Owner { get; set; }
    public void OwnerChange(Owner new_owner) 
    {
        _Owner = new_owner;
    }
}

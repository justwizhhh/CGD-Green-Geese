using System.Collections.Generic;
using UnityEngine;

public class VFXUtility : MonoBehaviour
{
    // ------------------------------
    //
    // Utility tools used in conjunction with UltEvents to create, enable, and disable a bulk number of particle objects
    //
    // ------------------------------

    /// <summary>
    /// Creates a new instance of a particle object and places it in the scene through world space.
    /// Used in conjunction with UltEvents, as an alternative to moving an already-existing particle object into world space.
    /// </summary>
    public static void CloneVFXInWorldSpace(
        ParticleSystem particles, 
        Vector3 position, Quaternion rotation, Transform parent,
        bool is_enabled)
    {
        ParticleSystem new_particles = Instantiate(particles, position, rotation, parent);

        if (is_enabled)
        {
            new_particles.gameObject.SetActive(true);
            new_particles.Play();
        }
        else
        {
            new_particles.gameObject.SetActive(false);
        }
    }
}

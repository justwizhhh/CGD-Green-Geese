using UnityEngine;

public struct NodeRigidbodyCache
{
    // ------------------------------
    //
    // Utility class for storing and assigning value-equal rigidbody info to rigidbody components
    // Subject to change and being expanded with additional rigidbody values if needed
    //
    // ------------------------------

    private float mass;
    private float linear_damping;
    private float angular_damping;
    private CollisionDetectionMode collision_detection_mode;
    private RigidbodyConstraints constraints;

    public void SetCachedValues(Rigidbody cached_rb)
    {
        mass = cached_rb.mass;
        linear_damping = cached_rb.linearDamping;
        angular_damping = cached_rb.angularDamping;
        collision_detection_mode = cached_rb.collisionDetectionMode;
        constraints = cached_rb.constraints;
    }

    public void AssignCachedValuesToRigidbody(Rigidbody assigned_rb)
    {
        assigned_rb.mass = mass;
        assigned_rb.linearDamping = linear_damping;
        assigned_rb.angularDamping = angular_damping;
        assigned_rb.collisionDetectionMode = collision_detection_mode;
        assigned_rb.constraints = constraints;
    }
}

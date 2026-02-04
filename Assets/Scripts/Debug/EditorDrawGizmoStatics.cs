using UnityEngine;

namespace ScrapMetalEditor
{
    public class EditorDrawGizmoStatics
    {
        public static void DrawColliderOutline(BoxCollider box, float repeatForThickness = 1)
        {
            for (int i = 0; i < repeatForThickness; i++)
            {
                Gizmos.DrawWireCube(box.center, box.size * (1- (0.001f * i)));
            }
        }

        public static void DrawColliderOutline(SphereCollider sphere, float repeatForThickness = 1)
        {
            for (int i = 0; i < repeatForThickness; i++)
            {
                Gizmos.DrawWireSphere(sphere.center, sphere.radius * (1 - (0.001f * i)));
            }
        }

        public static void DrawColliderOutline(Collider col, float repeatForThickness = 1)
        {
            Gizmos.matrix = col.transform.localToWorldMatrix;

            if (col.GetType() == typeof(BoxCollider))
            {
                DrawColliderOutline((BoxCollider)col, repeatForThickness);
            }
            else if (col.GetType() == typeof(SphereCollider))
            {
                DrawColliderOutline((SphereCollider)col, repeatForThickness);
            }
            else
            {
                Gizmos.DrawIcon(col.transform.position, "colGizmoError.tif");
            }
        }

        public static void DrawColliderShaded(BoxCollider box)
        {
            Gizmos.DrawCube( box.center, box.size);
        }

        public static void DrawColliderShaded(SphereCollider sphere)
        {
            Gizmos.DrawSphere(sphere.center, sphere.radius);
        }

        public static void DrawColliderShaded(Collider col) 
        {
            Gizmos.matrix = col.transform.localToWorldMatrix;

            if (col.GetType() == typeof(BoxCollider))
            {
                DrawColliderShaded((BoxCollider)col);
            }
            else if (col.GetType() == typeof(SphereCollider)) 
            {
                DrawColliderShaded((SphereCollider)col);
            }
            else 
            {
                Gizmos.DrawIcon(col.transform.position, "colGizmoError.tif");
            }
        }
    }
}

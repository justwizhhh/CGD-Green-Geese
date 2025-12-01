using UnityEngine;

namespace ScrapMetalEditor
{
    public class EditorDrawGizmoStatics
    {
        public static void DrawColliderOutline(BoxCollider box)
        {
            Gizmos.DrawWireCube(box.center, box.size);
        }

        public static void DrawColliderOutline(SphereCollider sphere)
        {
            Gizmos.DrawWireSphere(sphere.center, sphere.radius);
        }

        public static void DrawColliderOutline(Collider col)
        {
            Gizmos.matrix = col.transform.localToWorldMatrix;

            if (col.GetType() == typeof(BoxCollider))
            {
                DrawColliderOutline((BoxCollider)col);
            }
            else if (col.GetType() == typeof(SphereCollider))
            {
                DrawColliderOutline((SphereCollider)col);
            }
            else
            {
                Gizmos.DrawIcon(col.transform.position, "green.tiff");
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
                Gizmos.DrawIcon(col.transform.position, "green.tif"); ;
            }
        }
    }
}

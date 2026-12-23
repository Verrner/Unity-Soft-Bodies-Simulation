using UnityEngine;

namespace SBS.Collisions
{
    public class SBSMeshCollider : MonoBehaviour, IMeshCollider
    {
        [SerializeField] private MeshFilter filter;

        public Vector3 Center => transform.position;
        public Mesh Mesh => filter.sharedMesh;
        public Vector3 Scale => transform.localScale;
    }
}
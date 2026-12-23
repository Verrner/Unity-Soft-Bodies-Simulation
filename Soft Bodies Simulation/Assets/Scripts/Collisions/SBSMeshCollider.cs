using UnityEngine;

namespace SBS.Collisions
{
    [RequireComponent(typeof(MeshFilter))]
    public class SBSMeshCollider : MonoBehaviour, ICollider
    {
        [SerializeField] private MeshFilter meshFilter;

        private IConvexColliderPart[] _convexParts;
        IConvexColliderPart[] ICollider.ConvexParts => _convexParts;

        private void Awake()
        {
            _convexParts = new IConvexColliderPart[]
                { new MeshConvexColliderPart(meshFilter.sharedMesh.vertices, transform) };
        }
    }
}
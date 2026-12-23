using UnityEngine;

namespace SBS.Collisions
{
    public sealed class SBSSphereCollider : MonoBehaviour, ICollider
    {
        [SerializeField] private float radius;
        
        private IConvexColliderPart[] _convexParts;
        IConvexColliderPart[] ICollider.ConvexParts => _convexParts;

        private void Awake() => _convexParts = new IConvexColliderPart[] { new SphereConvexColliderPart(radius, transform) };

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, radius);
        }
    }
}
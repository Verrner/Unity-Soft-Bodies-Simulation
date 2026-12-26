using System.Linq;
using UnityEngine;

namespace SBS.Collisions
{
    public sealed class CollisionsManager : MonoBehaviour
    {
        [SerializeField] private GameObject[] colliders;

        private (ICollider, GameObject)[] _collidersCasted;

        private void Awake()
        {
            _collidersCasted = colliders.Where(c => c.TryGetComponent<ICollider>(out _))
                .Select(c => (c.GetComponent<ICollider>(), c)).ToArray();
        }

        private void OnDrawGizmos()
        {
            if (!Application.isPlaying || _collidersCasted == null)
                return;

            foreach (var (collider, obj) in _collidersCasted)
            {
                foreach (var (collider1, obj1) in _collidersCasted)
                {
                    if (obj1 == obj)
                        continue;

                    var collisionContext = collider.IsColliding(collider1);
                    if (collisionContext.Type == CollisionContextType.Collided)
                    {
                        Gizmos.color = Color.red;
                        Gizmos.DrawWireSphere(collisionContext.Point, .05f);
                        Gizmos.color = Color.blue;
                        Gizmos.DrawLine(collisionContext.Point, collisionContext.Point + collisionContext.Normal);
                        
                        //Debug.Log($"{obj.name} collides with {collider1}\nPoint: {collisionContext.Point}; Normal: {collisionContext.Normal}; Depth: {collisionContext.Depth}");
                    }
                    else if (collisionContext.Type == CollisionContextType.Exception)
                        Debug.LogError($"Collision exception with {obj.name}: {collisionContext.ExceptionMessage}");
                }
            }
        }
    }
}
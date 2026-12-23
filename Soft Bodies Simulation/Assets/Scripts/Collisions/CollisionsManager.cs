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

        private void Update()
        {
            foreach (var (collider, obj) in _collidersCasted)
            {
                foreach (var (collider1, obj1) in _collidersCasted)
                {
                    if (obj1 == obj)
                        continue;
                    
                    if (collider.IsColliding(collider1).Collided)
                        Debug.Log($"{obj.name} collides with {collider1}");
                }
            }
        }
    }
}
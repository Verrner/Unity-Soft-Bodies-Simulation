using UnityEngine;

namespace SBS.Collisions
{
    public struct CollisionContext
    {
        public readonly bool Collided;
        
        public readonly Vector3 Point;
        public readonly Vector3 Normal;
        public readonly float IntersectionDepth;

        private CollisionContext(bool collided, Vector3 point, Vector3 normal, float depth)
        {
            Collided = collided;
            Point = point;
            Normal = normal;
            IntersectionDepth = depth;
        }

        internal static CollisionContext CreateNotCollidedContext() => 
            new CollisionContext(false, Vector3.zero, Vector3.zero, 0);
        internal static CollisionContext CreateCollidedContext(Vector3 point, Vector3 normal, float depth) =>
            new CollisionContext(true, point, normal, depth);
    }
}
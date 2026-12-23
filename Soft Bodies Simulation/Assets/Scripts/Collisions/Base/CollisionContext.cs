using System;
using UnityEngine;

namespace SBS.Collisions
{
    public enum CollisionContextType
    {
        Collided,
        NotCollided,
        Exception
    }
    
    public struct CollisionContext
    {
        public readonly CollisionContextType Type;
        
        public readonly Vector3 Point;
        public readonly Vector3 Normal;
        public readonly float IntersectionDepth;

        public readonly string CollisionExceptionMessage;

        private CollisionContext(CollisionContextType type, Vector3 point, Vector3 normal, float depth, string collisionExceptionMessage)
        {
            Type = type;
            Point = point;
            Normal = normal;
            IntersectionDepth = depth;
            CollisionExceptionMessage = collisionExceptionMessage;
        }

        internal static CollisionContext CreateNotCollidedContext() => 
            new CollisionContext(CollisionContextType.NotCollided, Vector3.zero, Vector3.zero, 0, string.Empty);
        internal static CollisionContext CreateCollidedContext(Vector3 point, Vector3 normal, float depth) =>
            new CollisionContext(CollisionContextType.Collided, point, normal, depth, string.Empty);
        internal static CollisionContext CreateExceptionContext(string message) =>
            new CollisionContext(CollisionContextType.Exception, Vector3.zero, Vector3.zero, 0, message);
    }
}
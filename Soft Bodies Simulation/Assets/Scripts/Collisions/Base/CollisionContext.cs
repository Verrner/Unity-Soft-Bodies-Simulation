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
        
        public readonly Vector3[] Points;
        public readonly Vector3 Normal;
        public readonly float Depth;
        
        public readonly string ExceptionMessage;

        private CollisionContext(CollisionContextType type, Vector3[] points, Vector3 normal, float depth, string exceptionMessage)
        {
            Type = type;
            Points = points;
            Normal = normal;
            Depth = depth;
            ExceptionMessage = exceptionMessage;
        }

        internal static CollisionContext CreateNotCollidedContext() => 
            new CollisionContext(CollisionContextType.NotCollided, null, Vector3.zero, 0, string.Empty);
        internal static CollisionContext CreateCollidedContext(Vector3[] points, Vector3 normal, float depth) =>
            new CollisionContext(CollisionContextType.Collided, points, normal, depth, string.Empty);
        internal static CollisionContext CreateExceptionContext(string message) =>
            new CollisionContext(CollisionContextType.Exception, null, Vector3.zero, 0, message);
    }
}
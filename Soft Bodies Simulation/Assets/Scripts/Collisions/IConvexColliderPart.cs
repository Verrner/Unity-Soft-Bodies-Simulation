using UnityEngine;

namespace SBS.Collisions
{
    public interface IConvexColliderPart
    {
        private const float Precision = 0.0001f;
        
        protected Vector3 GetSupportPoint(Vector3 direction);
        
        public CollisionContext IsColliding(IConvexColliderPart collider)
        {
            var origin = Vector3.right;
            var direction = -origin.normalized;
            var simplexPoint = GetSimplexPoint(collider, direction);
            if (PointInvalid(simplexPoint.DifferencePoint, direction))
                return CollisionContext.CreateNotCollidedContext();
            
            var simplex = Simplex.FromSinglePoint(simplexPoint);
            
            while (true)
            {
                (simplex, direction) = simplex.UpdateSimplex();
                
                if (simplex.GetSimplexType() == SimplexType.Tetrahedron)
                    return CollisionContext.CreateCollidedContext(Vector3.zero, Vector3.zero, 0);
                
                simplexPoint = GetSimplexPoint(collider, direction);

                if (PointInvalid(simplexPoint.DifferencePoint, direction) || simplex.ContainsPoint(simplexPoint))
                    return CollisionContext.CreateNotCollidedContext();
                
                simplex = simplex.AddPoint(simplexPoint);
            }
        }

        private bool PointInvalid(Vector3 point, Vector3 direction) => Vector3.Dot(direction, point) < -Precision;

        private SimplexPoint GetSimplexPoint(IConvexColliderPart collider, Vector3 direction)
        {
            var pointA = GetSupportPoint(direction);
            var pointB = collider.GetSupportPoint(-direction);
            return SimplexPoint.Create(pointA, pointB);
        }
    }
}
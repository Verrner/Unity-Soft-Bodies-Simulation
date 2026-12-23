using System;
using UnityEngine;

namespace SBS.Collisions
{
    public interface IConvexColliderPart
    {
        protected Vector3 Center { get; }
        protected Vector3 GetSupportPoint(Vector3 direction);
        
        public CollisionContext IsColliding(IConvexColliderPart collider)
        {
            var origin = Center - collider.Center;
            var direction = -origin.normalized;
            var simplexPoint = GetSimplexPoint(collider, direction);
            if (PointInvalid(simplexPoint.DifferencePoint, direction))
                return CollisionContext.CreateNotCollidedContext();
            
            var simplex = Simplex.FromSinglePoint(simplexPoint);
            
            while (true)
            {
                direction = simplex.GetDirection();
                simplexPoint = GetSimplexPoint(collider, direction);

                if (PointInvalid(simplexPoint.DifferencePoint, direction))
                    return CollisionContext.CreateNotCollidedContext();
                
                simplex = simplex.UpdatePoints(simplexPoint);

                if (simplex.IsTriangle() && simplex.IsInside())
                    throw new NotImplementedException();
            }
        }

        private bool PointInvalid(Vector3 point, Vector3 direction) => Vector3.Dot(direction, point) < 0;

        private SimplexPoint GetSimplexPoint(IConvexColliderPart collider, Vector3 direction)
        {
            var pointA = GetSupportPoint(direction);
            var pointB = collider.GetSupportPoint(-direction);
            return SimplexPoint.Create(pointA, pointB);
        }
    }
}
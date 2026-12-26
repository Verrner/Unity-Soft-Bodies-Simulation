using UnityEngine;

namespace SBS.Collisions
{
    public interface IConvexColliderPart
    {
        private const float GJKPrecision = 0.0001f;
        private const int MaxGJKIterations = 100;
        
        private const float EPAPrecision = 0.0001f;
        private const int MaxEPAIterations = 1000;
        
        protected Vector3 GetSupportPoint(Vector3 direction);
        
        public CollisionContext IsColliding(IConvexColliderPart collider)
        {
            var origin = Vector3.right;
            var direction = -origin.normalized;
            var simplexPoint = GetSimplexPoint(collider, direction);
            if (PointInvalid(simplexPoint.DifferencePoint, direction))
                return CollisionContext.CreateNotCollidedContext();
            
            var simplex = Simplex.FromSinglePoint(simplexPoint);
            
            for (var i = 0; i < MaxGJKIterations; i++)
            {
                (simplex, direction) = simplex.UpdateSimplex();
                
                if (simplex.GetSimplexType() == SimplexType.Tetrahedron)
                    return GetCollidedContext(simplex, collider);
                
                simplexPoint = GetSimplexPoint(collider, direction);

                if (PointInvalid(simplexPoint.DifferencePoint, direction))
                    return CollisionContext.CreateNotCollidedContext();

                if (simplex.ContainsPoint(simplexPoint))
                    return CollisionContext.CreateExceptionContext($"GJK stagnation. Point: {simplexPoint.DifferencePoint}");
                
                simplex = simplex.AddPoint(simplexPoint);
            }

            return CollisionContext.CreateExceptionContext("GJK stagnation. Iterations limit reached.");
        }

        private bool PointInvalid(Vector3 point, Vector3 direction) => Vector3.Dot(direction, point) < -GJKPrecision;

        private CollisionContext GetCollidedContext(Simplex simplex, IConvexColliderPart collider)
        {
            var polytope = EPAPolytope.CreateFromSimplex(simplex, out var valid);

            if (!valid)
                return CollisionContext.CreateExceptionContext("EPA initial simplex is invalid.");
            
            for (var i = 0; i < MaxEPAIterations; i++)
            {
                var closestFace = polytope.GetClosestFace();
                
                var newSimplexPoint = GetSimplexPoint(collider, closestFace.Normal);
                var supportPointProjection = Vector3.Dot(newSimplexPoint.DifferencePoint, closestFace.Normal);
                var difference = supportPointProjection - closestFace.DistanceFromOrigin;

                if (difference < -EPAPrecision)
                    return CollisionContext.CreateExceptionContext("EPA support points exception.");
                if (difference <= EPAPrecision || !polytope.AddNewPoint(newSimplexPoint, closestFace))
                {
                    var minU = 0f;
                    var minV = 0f;
                    var minW = 0f;
                    var minPoint1 = polytope.GetPoint(closestFace.Point1Index);
                    var minPoint2 = polytope.GetPoint(closestFace.Point2Index);
                    var minPoint3 = polytope.GetPoint(closestFace.Point3Index);
                    var minUVW = float.MaxValue;
                    
                    foreach (var face in polytope.GetClosestFaces(closestFace.DistanceFromOrigin))
                    {
                        var point1 = polytope.GetPoint(face.Point1Index);
                        var point2 = polytope.GetPoint(face.Point2Index);
                        var point3 = polytope.GetPoint(face.Point3Index);
                        var (u, v, w) = polytope.GetBarycentricCoordinates(closestFace);

                        var curMinUVW = Mathf.Min(u, v, w);
                        if (curMinUVW >= minUVW) continue;
                        minU  = u;
                        minV = v;
                        minW = w;
                        minUVW = curMinUVW;
                        minPoint1 = point1;
                        minPoint2 = point2;
                        minPoint3 = point3;
                    }

                    minU = Mathf.Max(0, minU);
                    minV = Mathf.Max(0, minV);
                    minW = Mathf.Max(0, minW);
                    
                    var multiplier = 1f / (minU + minV + minW);
                    minU *= multiplier;
                    minV *= multiplier;
                    minW *= multiplier;
                    
                    var collisionPoint = minPoint1.PointA * minU + minPoint2.PointA * minV + minPoint3.PointA * minW;
                    var normal = -closestFace.Normal;
                    var depth = closestFace.DistanceFromOrigin;
                    
                    return CollisionContext.CreateCollidedContext(collisionPoint, normal, depth);
                }
            }

            return CollisionContext.CreateExceptionContext("EPA stagnation. Iterations limit reached.");
        }
        
        private SimplexPoint GetSimplexPoint(IConvexColliderPart collider, Vector3 direction)
        {
            var point1 = GetSupportPoint(direction);
            var point2 = collider.GetSupportPoint(-direction);
            return SimplexPoint.Create(point1, point2);
        }
    }
}
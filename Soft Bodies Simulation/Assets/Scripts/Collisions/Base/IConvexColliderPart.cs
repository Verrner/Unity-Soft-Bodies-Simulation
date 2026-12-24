using UnityEngine;

namespace SBS.Collisions
{
    public interface IConvexColliderPart
    {
        private const float GJKPrecision = 0.001f;
        private const int MaxGJKIterations = 100;
        
        private const float EPAPrecision = 0.001f;
        private const float EPABarycentricCoordinatesPrecision = 0.001f;
        private const float EPABarycentricErrorPrecision = 0.001f;
        private const int MaxEPAIterations = 100;
        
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
                
                //Debug.Log($"Iteration {i}\nSimplex {simplex.GetSimplexType()}\nDirection {direction}\nPoint {simplexPoint.DifferencePoint}");
                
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
                if (difference <= EPAPrecision)
                {
                    var closestPoint = closestFace.Normal * closestFace.DistanceFromOrigin;
                    var point1 = polytope.GetPoint(closestFace.Point1Index);
                    var point2 = polytope.GetPoint(closestFace.Point2Index);
                    var point3 = polytope.GetPoint(closestFace.Point3Index);
                    var (u, v, w) = GetBarycentricCoordinates(closestPoint, point1.DifferencePoint, point2.DifferencePoint, point3.DifferencePoint);
                    
                    var reconstructedPoint = u * point1.DifferencePoint + v * point2.DifferencePoint + w * point3.DifferencePoint;

                    var scale = Mathf.Max(point1.DifferencePoint.sqrMagnitude, point2.DifferencePoint.sqrMagnitude, point3.DifferencePoint.sqrMagnitude);
                    var barycentricError = (reconstructedPoint - closestPoint).sqrMagnitude;
                    
                    if (u < -EPAPrecision || v  < -EPAPrecision || w < -EPAPrecision || barycentricError > scale * EPABarycentricErrorPrecision)
                        return CollisionContext.CreateExceptionContext("EPA barycentric coordinates exception.");
                    
                    var collisionPoint = point1.PointA * u + point2.PointA * v + point3.PointA * w;
                    var normal = -closestFace.Normal;
                    var depth = closestFace.DistanceFromOrigin;
                    
                    return CollisionContext.CreateCollidedContext(collisionPoint, normal, depth);
                }

                if (!polytope.AddNewPoint(newSimplexPoint))
                    return CollisionContext.CreateExceptionContext("EPA polytope expansion invalid.");
            }

            return CollisionContext.CreateExceptionContext("EPA stagnation. Iterations limit reached.");
        }

        private (float, float, float) GetBarycentricCoordinates(Vector3 closestPoint, Vector3 point1, Vector3 point2, Vector3 point3)
        {
            var vec1 = point2 - point1;
            var vec2 = point3 - point1;
            var vec3 = closestPoint - point1;


            var dot11 = Vector3.Dot(vec1, vec1);
            var dot12 = Vector3.Dot(vec1, vec2);
            var dot22 = Vector3.Dot(vec2, vec2);
            var dot31 = Vector3.Dot(vec3, vec1);
            var dot32 = Vector3.Dot(vec3, vec2);

            var denominator = dot11 * dot22 - dot12 * dot12;

            if (denominator < vec1.sqrMagnitude * vec2.sqrMagnitude * EPABarycentricCoordinatesPrecision)
                return (-1, -1, -1);
            
            var v = (dot22 * dot31 - dot12 * dot32) / denominator;
            var w = (dot11 * dot32 - dot12 * dot31) / denominator;
            var u = 1f - v - w;
            
            return (u, v, w);
        }
        
        private SimplexPoint GetSimplexPoint(IConvexColliderPart collider, Vector3 direction)
        {
            var point1 = GetSupportPoint(direction);
            var point2 = collider.GetSupportPoint(-direction);
            return SimplexPoint.Create(point1, point2);
        }
    }
}
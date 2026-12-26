using System.Collections.Generic;
using System.Linq;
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
        protected (Vector3[] points, Vector3 normal) GetFace(Vector3 direction);
        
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
                    var minClosestFace = closestFace;
                    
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
                        minClosestFace = face;
                    }

                    minU = Mathf.Max(0, minU);
                    minV = Mathf.Max(0, minV);
                    minW = Mathf.Max(0, minW);
                    
                    var multiplier = 1f / (minU + minV + minW);
                    minU *= multiplier;
                    minV *= multiplier;
                    minW *= multiplier;
                    
                    var collisionPoint = minPoint1.PointA * minU + minPoint2.PointA * minV + minPoint3.PointA * minW;
                    var normal = minClosestFace.Normal;
                    var depth = minClosestFace.DistanceFromOrigin;

                    var collisionPoints = GetCollisionPoints(collider, normal, collisionPoint);
                    return CollisionContext.CreateCollidedContext(collisionPoints, normal, depth);
                }
            }

            return CollisionContext.CreateExceptionContext("EPA stagnation. Iterations limit reached.");
        }

        private Vector3[] GetCollisionPoints(IConvexColliderPart collider, Vector3 normal, Vector3 epaPoint)
        {
            var faceA = GetFace(normal);
            var faceB = collider.GetFace(-normal);

            if (faceA.points.Length == 1)
                return faceA.points;
            if (faceB.points.Length == 1)
                return faceB.points;
            
            var useAAsReference = Vector3.Dot(faceA.normal, normal) >= Vector3.Dot(faceB.normal, -normal);
            
            var (reference, incident) = useAAsReference ? (faceA, faceB) : (faceB, faceA);
            
            if (reference.points.Length < 3 || Vector3.Dot(reference.normal, useAAsReference ? normal : -normal) < .99f)
                return new Vector3[] {epaPoint};

            var referenceCenter = reference.points.Aggregate(Vector3.zero, (current, point) => current + point);
            referenceCenter /= reference.points.Length;

            var polygon = new List<Vector3>(incident.points);

            for (var i = 0; i < reference.points.Length; i++)
            {
                var startPoint = reference.points[i];
                var endPoint = reference.points[(i + 1) % reference.points.Length];
                
                var sideNormal = Vector3.Cross(endPoint - startPoint, reference.normal).normalized;
                if (Vector3.Dot(sideNormal, referenceCenter - startPoint) > 0f)
                    sideNormal = -sideNormal;

                polygon = Clip(polygon, startPoint, sideNormal);
            }

            var resultingPoints = new List<Vector3>();

            foreach (var point in polygon)
            {
                var height = Vector3.Dot(point - reference.points[0], reference.normal);
                if (height > 0.0001f)
                    continue;
                resultingPoints.Add(point - reference.normal * height);
            }

            if (resultingPoints.Count == 0)
                return new Vector3[] {epaPoint};
            
            return resultingPoints.ToArray();
        }

        private List<Vector3> Clip(List<Vector3> polygon, Vector3 planePoint, Vector3 planeNormal)
        {
            var res = new List<Vector3>();

            for (var i = 0; i < polygon.Count; i++)
            {
                var point1 = polygon[i];
                var point2 = polygon[(i + 1) % polygon.Count];
                
                var d1 = Vector3.Dot(point1 - planePoint, planeNormal);
                var d2 = Vector3.Dot(point2 - planePoint, planeNormal);
                
                if (d1 <= 0f)
                    res.Add(point1);

                if (d1 * d2 < 0f)
                    res.Add(Vector3.Lerp(point1, point2, d1 / (d1 - d2)));
            }

            return res;
        }
        
        private SimplexPoint GetSimplexPoint(IConvexColliderPart collider, Vector3 direction)
        {
            var point1 = GetSupportPoint(direction);
            var point2 = collider.GetSupportPoint(-direction);
            return SimplexPoint.Create(point1, point2);
        }
    }
}
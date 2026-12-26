using System;
using System.Collections.Generic;
using UnityEngine;

namespace SBS.Collisions
{
    internal enum SimplexType
    {
        Point,
        Line,
        Triangle,
        Tetrahedron,
    }
    
    internal struct Simplex
    {
        private const float Precision = 0.0001f;
        
        private readonly SimplexPoint _point1;
        private readonly SimplexPoint _point2;
        private readonly SimplexPoint _point3;
        private readonly SimplexPoint _point4;

        private Simplex(SimplexPoint point1, SimplexPoint point2, SimplexPoint point3, SimplexPoint point4)
        {
            _point1 = point1;
            _point2 = point2;
            _point3 = point3;
            _point4 = point4;
        }

        internal static Simplex FromSinglePoint(SimplexPoint point) => 
            new Simplex(point, SimplexPoint.CreateNull(), SimplexPoint.CreateNull(), SimplexPoint.CreateNull());

        internal SimplexType GetSimplexType()
        {
            if (_point1.HasValue && !_point2.HasValue)
                return SimplexType.Point;
            if (_point2.HasValue && !_point3.HasValue)
                return SimplexType.Line;
            if (_point3.HasValue && !_point4.HasValue)
                return SimplexType.Triangle;
            if (_point4.HasValue)
                return SimplexType.Tetrahedron;
            
            throw new Exception();
        }

        internal (Simplex, Vector3) UpdateSimplex()
        {
            switch (GetSimplexType())
            {
                case SimplexType.Point:
                    return (this, -_point1.DifferencePoint.normalized);
                case SimplexType.Line:
                    return GetDirectionForLine();
                case SimplexType.Triangle:
                    return GetDirectionForTriangle();
                case SimplexType.Tetrahedron:
                    return GetDirectionForTetrahedron();
            }
            
            throw new Exception();
        }

        private (Simplex, Vector3) GetDirectionForLine()
        {
            var lineVector = _point2.DifferencePoint - _point1.DifferencePoint;
            var originVector = -_point1.DifferencePoint;

            if (Vector3.Dot(lineVector, originVector) > Precision)
            {
                var direction = Vector3.Cross(Vector3.Cross(lineVector, originVector), lineVector);
                if (direction.sqrMagnitude < Precision * Precision)
                {
                    var axis = Mathf.Abs(lineVector.x) < Mathf.Abs(lineVector.y) ? Vector3.right : Vector3.up;
                    direction = Vector3.Cross(lineVector, axis);
                }
                return (this, direction.normalized);
            }

            return (FromSinglePoint(_point1), originVector.normalized);
        }

        private (Simplex, Vector3) GetDirectionForTriangle()
        {
            var originVector = -_point1.DifferencePoint;
            var side1 = _point2.DifferencePoint - _point1.DifferencePoint;
            var side2 = _point3.DifferencePoint - _point1.DifferencePoint;

            var normal = Vector3.Cross(side2, side1);
            
            var direction1 = Vector3.Cross(normal, side1);
            if (Vector3.Dot(direction1, originVector) > Precision)
                return (new Simplex(_point1, _point2, SimplexPoint.CreateNull(), SimplexPoint.CreateNull()), direction1.normalized);

            var direction2 = Vector3.Cross(Vector3.Cross(side1, side2), side2);
            if (Vector3.Dot(direction2, originVector) > Precision)
                return (new Simplex(_point1, _point3, SimplexPoint.CreateNull(), SimplexPoint.CreateNull()), direction2.normalized);
            
            if (Vector3.Dot(normal, originVector) < -Precision)
                normal = -normal;

            return (this, normal.normalized);
        }

        private (Simplex, Vector3) GetDirectionForTetrahedron()
        {
            var originVector = -_point1.DifferencePoint;
            
            var normal1 = GetFaceNormal(_point1.DifferencePoint, _point2.DifferencePoint, _point3.DifferencePoint, _point4.DifferencePoint);
            var normal2 = GetFaceNormal(_point1.DifferencePoint, _point3.DifferencePoint, _point4.DifferencePoint, _point2.DifferencePoint);
            var normal3 = GetFaceNormal(_point1.DifferencePoint, _point4.DifferencePoint, _point2.DifferencePoint, _point3.DifferencePoint);

            if (Vector3.Dot(normal1, originVector) > Precision)
                return (new Simplex(_point1, _point2, _point3, SimplexPoint.CreateNull()), normal1.normalized);
            
            if (Vector3.Dot(normal2, originVector) > Precision)
                return (new Simplex(_point1, _point3, _point4, SimplexPoint.CreateNull()), normal2.normalized);
            
            if (Vector3.Dot(normal3, originVector) > Precision)
                return (new Simplex(_point1, _point4, _point2, SimplexPoint.CreateNull()), normal3.normalized);

            return (this, Vector3.zero);
        }

        internal Simplex AddPoint(SimplexPoint point) => new Simplex(point, _point1, _point2, _point3);

        internal bool ContainsPoint(SimplexPoint point) => 
            IsPointsEqual(_point1, point) || IsPointsEqual(_point2, point) || IsPointsEqual(_point3, point) || IsPointsEqual(_point4, point);

        private bool IsPointsEqual(SimplexPoint point1, SimplexPoint point2) => point1.HasValue &&
            (point1.DifferencePoint - point2.DifferencePoint).sqrMagnitude <= Precision * Precision;

        private Vector3 GetFaceNormal(Vector3 point1, Vector3 point2, Vector3 point3, Vector3 oppositePoint)
        {
            var normal = Vector3.Cross(point2 - point1, point3 - point1);
            
            if (Vector3.Dot(normal, oppositePoint - point1) > 0f)
                normal = -normal;

            return normal.normalized;
        }
        
        internal List<SimplexPoint> GetPointsList() => new List<SimplexPoint>() { _point1, _point2, _point3, _point4 };
    }
}
using System;
using UnityEngine;

namespace SBS.Collisions
{
    internal struct Simplex
    {
        private readonly SimplexPoint _point1;
        private readonly SimplexPoint _point2;
        private readonly SimplexPoint _point3;

        private Simplex(SimplexPoint point1, SimplexPoint point2, SimplexPoint point3)
        {
            _point1 = point1;
            _point2 = point2;
            _point3 = point3;
        }

        internal static Simplex FromSinglePoint(SimplexPoint point) => new Simplex(point, SimplexPoint.CreateNull(), SimplexPoint.CreateNull());

        internal Vector3 GetDirection()
        {
            if (_point1.HasValue && !_point2.HasValue && !_point3.HasValue)
                return -_point1.DifferencePoint.normalized;

            if (_point1.HasValue && _point2.HasValue && !_point3.HasValue)
                return GetDirectionForLine(_point1.DifferencePoint, _point2.DifferencePoint);

            if (_point1.HasValue && _point2.HasValue && _point3.HasValue)
            {
                var direction1 = GetDirectionForLine(_point2.DifferencePoint, _point3.DifferencePoint);
                var direction2 = GetDirectionForLine(_point3.DifferencePoint, _point1.DifferencePoint);
                
                return Vector3.Dot(direction1, Vector3.zero) >= Vector3.Dot(direction2, Vector3.zero) ? direction1 : direction2;
            }
            
            throw new Exception();
        }

        private Vector3 GetDirectionForLine(Vector3 point1, Vector3 point2)
        {
            var lineVector = (point2 - point1).normalized;
            var originVector = -point2.normalized;

            return Vector3.Cross(Vector3.Cross(lineVector, originVector), lineVector).normalized;
        }

        internal Simplex UpdatePoints(SimplexPoint newPoint)
        {
            if (_point1.HasValue && _point2.HasValue && _point3.HasValue)
                return new Simplex(_point2, _point3, newPoint);
            
            if (!_point1.HasValue)
                return new Simplex(newPoint, SimplexPoint.CreateNull(), SimplexPoint.CreateNull());
            if (!_point2.HasValue)
                return new Simplex(_point1, newPoint, SimplexPoint.CreateNull());
            if (!_point3.HasValue)
                return new Simplex(_point1, _point2, newPoint);

            throw new Exception();
        }

        internal bool IsTriangle() => _point1.HasValue && _point2.HasValue && _point3.HasValue;
        
        internal bool IsInside()
        {
            if (!IsTriangle())
                throw new Exception();

            var direction1 = GetDirectionForLine(_point2.DifferencePoint, _point3.DifferencePoint);
            var direction2 = GetDirectionForLine(_point3.DifferencePoint, _point1.DifferencePoint);
            
            return Vector3.Dot(direction1, Vector3.zero) <= 0 && Vector3.Dot(direction2, Vector3.zero) <= 0;
        }
    }
}
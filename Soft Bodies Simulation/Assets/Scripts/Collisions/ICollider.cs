using System;
using UnityEngine;

namespace SBS.Collisions
{
    internal struct Simplex
    {
        private readonly Vector3? _point1;
        private readonly Vector3? _point2;
        private readonly Vector3? _point3;

        private Simplex(Vector3? point1, Vector3? point2, Vector3? point3)
        {
            _point1 = point1;
            _point2 = point2;
            _point3 = point3;
        }

        internal static Simplex FromSinglePoint(Vector3 point) => new Simplex(point, null, null);

        internal Vector3 GetDirection()
        {
            if (_point1.HasValue && !_point2.HasValue && !_point3.HasValue)
                return -_point1.Value.normalized;

            if (_point1.HasValue && _point2.HasValue && !_point3.HasValue)
                return GetDirectionForLine(_point1.Value, _point2.Value);

            if (_point1.HasValue && _point2.HasValue && _point3.HasValue)
            {
                var direction1 = GetDirectionForLine(_point2.Value, _point3.Value);
                var direction2 = GetDirectionForLine(_point3.Value, _point1.Value);
                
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

        internal Simplex UpdatePoints(Vector3 newPoint)
        {
            if (_point1.HasValue && _point2.HasValue && _point3.HasValue)
                return new Simplex(_point2, _point3, newPoint);
            
            if (_point1 == null)
                return new Simplex(newPoint, null, null);
            if (_point2 == null)
                return new Simplex(_point1, newPoint, null);
            if (_point3 == null)
                return new Simplex(_point1, _point2, newPoint);

            throw new Exception();
        }

        internal bool IsTriangle() => _point1.HasValue && _point2.HasValue && _point3.HasValue;
        
        internal bool IsInside()
        {
            if (!IsTriangle())
                throw new Exception();

            var direction1 = GetDirectionForLine(_point2.Value, _point3.Value);
            var direction2 = GetDirectionForLine(_point3.Value, _point1.Value);
            
            return Vector3.Dot(direction1, Vector3.zero) <= 0 && Vector3.Dot(direction2, Vector3.zero) <= 0;
        }
    }
    
    public interface ICollider
    {
        public Vector3 Center { get; }
        public Vector3 GetSupportPoint(Vector3 direction);
        
        public bool IsColliding(ICollider collider)
        {
            var origin = Center - collider.Center;
            var direction = -origin.normalized;
            var supportPoint = GetSupportPoint(direction) - collider.GetSupportPoint(-direction);
            if (PointInvalid(supportPoint, direction))
                return false;
            
            var simplex = Simplex.FromSinglePoint(supportPoint);
            
            while (true)
            {
                direction = simplex.GetDirection();
                supportPoint = GetSupportPoint(direction) - collider.GetSupportPoint(-direction);

                if (PointInvalid(supportPoint, direction))
                    return false;
                
                simplex = simplex.UpdatePoints(supportPoint);

                if (simplex.IsTriangle() && simplex.IsInside())
                    return true;
            }
        }

        private bool PointInvalid(Vector3 point, Vector3 direction) => Vector3.Dot(direction, point) < 0;
    }
}
using UnityEngine;

namespace SBS.Collisions
{
    public sealed class BoxConvexColliderPart : IConvexColliderPart
    {
        private readonly Bounds _bounds;
        private readonly Transform _transform;

        public BoxConvexColliderPart(Bounds bounds, Transform transform)
        {
            _bounds = bounds;
            _transform = transform;
        }

        Vector3 IConvexColliderPart.GetSupportPoint(Vector3 direction)
        {
            direction = _transform.InverseTransformDirection(direction);

            Vector3 point = new Vector3(
                (direction.x >= 0 ? _bounds.extents.x : -_bounds.extents.x) + _bounds.center.x,
                (direction.y >= 0 ? _bounds.extents.y : -_bounds.extents.y) + _bounds.center.y,
                (direction.z >= 0 ? _bounds.extents.z : -_bounds.extents.z) + _bounds.center.z
            );

            return _transform.TransformPoint(point);
        }

        (Vector3[] points, Vector3 normal) IConvexColliderPart.GetFace(Vector3 direction)
        {
            direction = _transform.InverseTransformDirection(direction);
            var maxDot = float.MinValue;
            var closestNormal = Vector3.zero;
            var bestAxisIndex = 0;
            var bestSign = 1;
            
            ForAxis(0, direction, ref maxDot, ref closestNormal, ref bestAxisIndex, ref bestSign);
            ForAxis(1, direction, ref maxDot, ref closestNormal, ref bestAxisIndex, ref bestSign);
            ForAxis(2, direction, ref maxDot, ref closestNormal, ref bestAxisIndex, ref bestSign);
            
            var u = (bestAxisIndex + 1) % 3;
            var v = (bestAxisIndex + 2) % 3;
            var signs = new[] { (-1f, -1f), (1f, -1f), (1f, 1f), (-1f, 1f) };
            var points = new Vector3[4];

            for (var i = 0; i < 4; i++)
            {
                var point = Vector3.zero;
                point[bestAxisIndex] = bestSign * _bounds.extents[bestAxisIndex];
                point[u] = signs[i].Item1 * _bounds.extents[u];
                point[v] = signs[i].Item2 * _bounds.extents[v];
                points[i] = _transform.TransformPoint(_bounds.center + point);
            }

            return (points, _transform.TransformDirection(closestNormal));
        }

        private void ForAxis(int axisIndex, Vector3 direction, ref float maxDot, ref Vector3 closestNormal, ref int bestAxisIndex, ref int bestSign)
        {
            ForSign(axisIndex, -1, direction, ref maxDot, ref closestNormal, ref bestAxisIndex, ref bestSign);
            ForSign(axisIndex, 1, direction, ref maxDot, ref closestNormal, ref bestAxisIndex, ref bestSign);
        }

        private void ForSign(int axisIndex, int sign, Vector3 direction, ref float maxDot, ref Vector3 closestNormal, ref int bestAxisIndex, ref int bestSign)
        {
            var normal = Vector3.zero;
            normal[axisIndex] = sign;
            var dot = Vector3.Dot(normal, direction);
            if (dot < maxDot) return;
            
            maxDot = dot;
            closestNormal = normal;
            bestAxisIndex = axisIndex;
            bestSign = sign;
        }
    }
}
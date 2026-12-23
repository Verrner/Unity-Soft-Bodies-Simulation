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
    }
}
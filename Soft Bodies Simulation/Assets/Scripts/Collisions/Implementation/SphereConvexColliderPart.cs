using UnityEngine;

namespace SBS.Collisions
{
    public sealed class SphereConvexColliderPart : IConvexColliderPart
    {
        private readonly float _radius;
        private readonly Transform _transform;

        public SphereConvexColliderPart(float radius, Transform transform)
        {
            _radius = radius;
            _transform = transform;
        }

        Vector3 IConvexColliderPart.GetSupportPoint(Vector3 direction)
        {
            direction = _transform.InverseTransformDirection(direction);
            var point = direction * _radius;
            return _transform.TransformPoint(point);
        }
    }
}
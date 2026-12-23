using UnityEngine;

namespace SBS.Collisions
{
    public sealed class MeshConvexColliderPart : IConvexColliderPart
    {
        private readonly Vector3[] _vertices;
        private readonly Transform _transform;

        public MeshConvexColliderPart(Vector3[] vertices, Transform transform)
        {
            _vertices = vertices;
            _transform = transform;
        }

        Vector3 IConvexColliderPart.GetSupportPoint(Vector3 direction)
        {
            direction = _transform.InverseTransformDirection(direction);
            var maxVertex = _vertices[0];
            var maxDot = Vector3.Dot(direction, maxVertex);

            for (var i = 1; i < _vertices.Length; i++)
            {
                var dot = Vector3.Dot(direction, _vertices[i]);
                if (dot <= maxDot) continue;
                
                maxDot = dot;
                maxVertex = _vertices[i];
            }
            
            return _transform.TransformPoint(maxVertex);
        }
    }
}
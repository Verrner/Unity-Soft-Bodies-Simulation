using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SBS.Collisions
{
    public sealed class MeshConvexColliderPart : IConvexColliderPart
    {
        private readonly Vector3[] _vertices;
        private readonly List<(Vector3 normal, float distance, List<Vector3> vertices)> _faces = new List<(Vector3 normal, float distance, List<Vector3> vertices)>();
        private readonly Transform _transform;

        public MeshConvexColliderPart(Vector3[] vertices, int[] triangles, Transform transform)
        {
            _vertices = vertices;
            _transform = transform;
            
            var meshCenter = vertices.Aggregate(Vector3.zero, (current, vertex) => current + vertex) / vertices.Length;

            for (var i = 0; i < triangles.Length; i += 3)
            {
                var vertex1 = vertices[triangles[i]];
                var vertex2 = vertices[triangles[i + 1]];
                var vertex3 = vertices[triangles[i + 2]];
                var normal = Vector3.Cross(vertex2 - vertex1, vertex3 - vertex1);
                if (normal == Vector3.zero)
                    continue;
                
                normal.Normalize();

                if (Vector3.Dot(normal, meshCenter - vertex1) > 0f)
                    normal = -normal;
                var distance = Vector3.Dot(normal, vertex1);

                var index = _faces.FindIndex(f =>
                    Vector3.Dot(normal, f.normal) >= .9999f && Mathf.Abs(f.distance - distance) < .0001f);
                if (index == -1)
                {
                    _faces.Add((normal, distance, new List<Vector3>()));
                    index = _faces.Count - 1;
                }

                foreach (var curVertex in new[] { vertex1, vertex2, vertex3 })
                {
                    if (!_faces[index].vertices.Contains(curVertex))
                        _faces[index].vertices.Add(curVertex);
                }
            }

            foreach (var (normal, _, verts) in _faces)
            {
                var faceCenter = verts.Aggregate(Vector3.zero, (current, vertex) => current + vertex) / verts.Count;
                var xAxis = (verts[0] - faceCenter).normalized;
                var yAxis = Vector3.Cross(normal, xAxis).normalized;

                float GetAngle(Vector3 point) => 
                    Mathf.Atan2(
                        Vector3.Dot(point - faceCenter, xAxis),
                        Vector3.Dot(point - faceCenter, yAxis));
                verts.Sort((a, b) => GetAngle(a).CompareTo(GetAngle(b)));
            }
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

        (Vector3[] points, Vector3 normal) IConvexColliderPart.GetFace(Vector3 direction)
        {
            var localToWorldMatrix = _transform.localToWorldMatrix.transpose;
            var best = _faces
                .Select(f => (normal: localToWorldMatrix.MultiplyVector(f.normal).normalized, f.vertices))
                .OrderByDescending(f => Vector3.Dot(direction, f.normal))
                .First();
            
            return (best.vertices.Select(_transform.TransformPoint).ToArray(), best.normal);
        }
    }
}
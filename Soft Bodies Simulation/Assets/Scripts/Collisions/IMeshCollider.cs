using UnityEngine;

namespace SBS.Collisions
{
    public interface IMeshCollider : ICollider
    {
        public Mesh Mesh { get; }
        public Vector3 Scale { get; }

        Vector3 ICollider.GetSupportPoint(Vector3 direction)
        {
            var maxPoint = Vector3.zero;
            var maxDot = -1f;

            foreach (var point in Mesh.vertices)
            {
                var dot = Vector3.Dot(point, direction);
                if (dot > maxDot)
                {
                    maxDot = dot;
                    maxPoint = point;
                }
            }

            return Center + new Vector3(maxPoint.x * Scale.x, maxPoint.y * Scale.y, maxPoint.z * Scale.z);
        }
    }
}
using UnityEngine;

namespace SBS.Collisions
{
    public interface ISphereCollider : ICollider
    {
        public float Radius { get; }
        public Vector3 Scale { get; }

        Vector3 ICollider.GetSupportPoint(Vector3 direction)
        {
            var radiusVector = direction * Radius;
            return Center + new Vector3(radiusVector.x * Scale.x, radiusVector.y * Scale.y, radiusVector.z * Scale.z);
        }
    }
}
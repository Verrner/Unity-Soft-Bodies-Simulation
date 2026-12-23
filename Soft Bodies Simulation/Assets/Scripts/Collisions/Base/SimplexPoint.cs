using UnityEngine;

namespace SBS.Collisions
{
    internal struct SimplexPoint
    {
        internal readonly bool HasValue;
        internal readonly Vector3 DifferencePoint;
        internal readonly Vector3 PointA;
        internal readonly Vector3 PointB;

        private SimplexPoint(bool hasValue, Vector3 different, Vector3 pointA, Vector3 pointB)
        {
            HasValue = hasValue;
            DifferencePoint = different;
            PointA = pointA;
            PointB = pointB;
        }
        
        internal static SimplexPoint CreateNull() => new SimplexPoint(false, Vector3.zero, Vector3.zero, Vector3.zero);
        internal static SimplexPoint Create(Vector3 pointA, Vector3 pointB) => new SimplexPoint(true, pointA - pointB, pointA, pointB);
    }
}
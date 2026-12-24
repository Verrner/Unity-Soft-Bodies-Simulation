using System.Collections.Generic;
using UnityEngine;

namespace SBS.Collisions
{
    internal struct EPAPolytopeFace
    {
        private const float EPAPolytopeFaceStraightPrecision = .0000001f;
        
        internal readonly int Point1Index;
        internal readonly int Point2Index;
        internal readonly int Point3Index;

        internal readonly Vector3 Normal;
        internal readonly float DistanceFromOrigin;

        private EPAPolytopeFace(int point1Index, int point2Index, int point3Index, Vector3 normal, float distanceFromOrigin)
        {
            Point1Index = point1Index;
            Point2Index = point2Index;
            Point3Index = point3Index;
            Normal = normal;
            DistanceFromOrigin = distanceFromOrigin;
        }

        internal static EPAPolytopeFace Create(int point1Index, int point2Index, int point3Index, List<SimplexPoint> points, bool allowSwapping, out bool valid)
        {
            var point1 = points[point1Index].DifferencePoint;
            var point2 = points[point2Index].DifferencePoint;
            var point3 = points[point3Index].DifferencePoint;

            var vec21 = point2 - point1;
            var vec31 = point3 - point1;
            
            var normal = Vector3.Cross(vec21, vec31);
            
            if (normal.sqrMagnitude <= vec21.sqrMagnitude * vec31.sqrMagnitude * EPAPolytopeFaceStraightPrecision * EPAPolytopeFaceStraightPrecision)
            {
                valid = false;
                return new EPAPolytopeFace();
            }
            
            normal = normal.normalized;
            
            var distance = Vector3.Dot(normal, point1);

            if (distance < 0f)
            {
                if (!allowSwapping)
                {
                    valid = false;
                    return new EPAPolytopeFace();
                }
                (point2Index, point3Index) = (point3Index, point2Index);
                normal = -normal;
                distance = -distance;
            }
            
            valid = true;
            
            return new EPAPolytopeFace(point1Index, point2Index, point3Index, normal, distance);
        }
    }
}
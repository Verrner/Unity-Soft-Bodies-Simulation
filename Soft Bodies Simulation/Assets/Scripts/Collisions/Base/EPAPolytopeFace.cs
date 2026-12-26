using System;
using System.Collections.Generic;
using UnityEngine;

namespace SBS.Collisions
{
    internal struct EPAPolytopeFace : IEquatable<EPAPolytopeFace>
    {
        private const float EPAPolytopeFaceStraightPrecision = .000001f;
        private const float EPAFaceDistancePrecision = 0.0001f;
        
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

        internal static EPAPolytopeFace CreateNew(int point1Index, int point2Index, int point3Index, List<SimplexPoint> points, out bool valid)
        {
            valid = WithCheckedNormal(point1Index, point2Index, point3Index, points, out var normal, out var distance);
            valid = valid && distance >= -EPAFaceDistancePrecision;
            if (valid && distance < 0)
                distance = 0f;
            return new EPAPolytopeFace(point1Index, point2Index, point3Index, normal, distance);
        }

        internal static EPAPolytopeFace CreateFromGJKSimplex(int point1Index, int point2Index, int point3Index,
            int oppositePointIndex, List<SimplexPoint> points, out bool valid)
        {
            var oppositePoint = points[oppositePointIndex].DifferencePoint;
            var point1 = points[point1Index].DifferencePoint;
            valid = WithCheckedNormal(point1Index, point2Index, point3Index, points, out var normal, out var distance);

            if (Vector3.Dot(normal, oppositePoint - point1) > 0f)
            {
                (point2Index, point3Index) = (point3Index, point2Index);
                normal = -normal;
                distance = -distance;
            }
            
            return new EPAPolytopeFace(point1Index, point2Index, point3Index, normal, distance);
        }
        
        private static bool WithCheckedNormal(int point1Index, int point2Index, int point3Index, List<SimplexPoint> points,
            out Vector3 normal, out float distance)
        {
            var point1 = points[point1Index].DifferencePoint;
            var point2 = points[point2Index].DifferencePoint;
            var point3 = points[point3Index].DifferencePoint;
            var vec21 = point2 - point1;
            var vec31 = point3 - point1;
            
            normal = Vector3.Cross(vec21, vec31);
            distance = 0;

            if (normal.sqrMagnitude <= vec21.sqrMagnitude * vec31.sqrMagnitude * EPAPolytopeFaceStraightPrecision * EPAPolytopeFaceStraightPrecision)
                return false;
            
            normal = normal.normalized;
            
            distance = Vector3.Dot(normal, point1);
            return true;
        }
        
        internal bool ContainsPoint(int point) => Point1Index == point || Point2Index == point || Point3Index == point;

        public bool Equals(EPAPolytopeFace other)
        {
            return Point1Index == other.Point1Index && Point2Index == other.Point2Index && Point3Index == other.Point3Index;
        }

        public override bool Equals(object obj)
        {
            return obj is EPAPolytopeFace other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Point1Index, Point2Index, Point3Index);
        }
    }
}
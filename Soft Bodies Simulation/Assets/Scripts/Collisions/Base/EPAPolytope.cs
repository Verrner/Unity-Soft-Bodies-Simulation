using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SBS.Collisions
{
    internal struct EPAPolytope
    {
        private const float EPAFaceVisibilityPrecision = 0.00001f;
        private const float EPAConvexityPrecision = 0.0001f;
        private const float EPABarycentricCoordinatesDenominatorPrecision = 0.00001f;
        private const float EPAFaceMinDistancePrecision = 0.0001f;
        
        private List<EPAPolytopeFace> _faces;
        private List<SimplexPoint> _points;
        
        private EPAPolytope(List<EPAPolytopeFace> faces, List<SimplexPoint> points)
        {
            _faces = faces;
            _points = points;
        }

        internal static EPAPolytope CreateFromSimplex(Simplex simplex, out bool valid)
        {
            var points = simplex.GetPointsList();
            var faces = new List<EPAPolytopeFace>
            {
                EPAPolytopeFace.CreateFromGJKSimplex(0, 1, 2, 3, points, out var valid1),
                EPAPolytopeFace.CreateFromGJKSimplex(0, 3, 1, 2, points, out var valid2),
                EPAPolytopeFace.CreateFromGJKSimplex(0, 2, 3, 1, points, out var valid3),
                EPAPolytopeFace.CreateFromGJKSimplex(1, 3, 2, 0, points, out var valid4)
            };
            
            valid = valid1 && valid2 && valid3 && valid4;
            
            return new EPAPolytope(faces, points);
        }

        internal EPAPolytopeFace GetClosestFace()
        {
            var minFace = _faces[0];
            for (var i = 1; i < _faces.Count; i++)
            {
                if (minFace.DistanceFromOrigin < _faces[i].DistanceFromOrigin)
                    continue;
                minFace = _faces[i];
            }

            return minFace;
        }

        internal EPAPolytopeFace[] GetClosestFaces(float distance) => _faces
            .Where(f => Mathf.Abs(f.DistanceFromOrigin - distance) <= EPAFaceMinDistancePrecision).ToArray();
        
        internal bool AddNewPoint(SimplexPoint point, EPAPolytopeFace closestFace)
        {
            var visible = new bool[_faces.Count];
            var start = _faces.IndexOf(closestFace);
            var stack = new Stack<int>();
            visible[start] = true;
            stack.Push(start);

            while (stack.Count > 0)
            {
                var current = _faces[stack.Pop()];
                for (var i = 0; i < _faces.Count; i++)
                {
                    var face = _faces[i];
                    if (visible[i] || !SharesEdge(current, face))
                        continue;

                    var local = point.DifferencePoint - _points[face.Point1Index].DifferencePoint;
                    if (Vector3.Dot(local, face.Normal) <= -EPAFaceVisibilityPrecision)
                        continue;

                    visible[i] = true;
                    stack.Push(i);
                }
            }
            
            var horizonEdges = new List<EPAPolytopeHorizonEdge>();
            var faces = new List<EPAPolytopeFace>(_faces);
            var points = new List<SimplexPoint>(_points);

            for (var i = faces.Count - 1; i >= 0; i--)
            {
                var face = faces[i];
                if (!visible[i])
                    continue;

                AddHorizonEdge(horizonEdges, face.Point1Index, face.Point2Index);
                AddHorizonEdge(horizonEdges, face.Point2Index, face.Point3Index);
                AddHorizonEdge(horizonEdges, face.Point3Index, face.Point1Index);

                faces.RemoveAt(i);
            }

            if (horizonEdges.Count < 3 || faces.Count == 0)
                return false;

            var newPointIndex = points.Count;
            points.Add(point);

            foreach (var edge in horizonEdges)
            {
                var point1 = points[edge.Point1].DifferencePoint;
                
                var newFace = EPAPolytopeFace.CreateNew(edge.Point1, edge.Point2, newPointIndex, points, out var valid);
                
                if (!valid)
                    return false;

                for (var i = 0; i < _points.Count; i++)
                {
                    var oldPoint = _points[i];
                    var oldPointDistance = Vector3.Dot(newFace.Normal, oldPoint.DifferencePoint - point1);
                    if (oldPointDistance >= EPAConvexityPrecision)
                        return false;
                }

                faces.Add(newFace);
            }
            
            _faces = new List<EPAPolytopeFace>(faces);
            _points = new List<SimplexPoint>(points);

            return true;
        }

        internal SimplexPoint GetPoint(int index) => _points[index];

        private void AddHorizonEdge(List<EPAPolytopeHorizonEdge> edges, int point1, int point2)
        {
            var reverseIndexEdge = edges.FindIndex(e => e.Point1 == point2 && e.Point2 == point1);

            if (reverseIndexEdge == -1)
                edges.Add(new EPAPolytopeHorizonEdge(point1, point2));
            else
                edges.RemoveAt(reverseIndexEdge);
        }
        
        private static bool SharesEdge(EPAPolytopeFace a, EPAPolytopeFace b)
        {
            var shared = 0;
            if (b.ContainsPoint(a.Point1Index)) shared++;
            if (b.ContainsPoint(a.Point2Index)) shared++;
            if (b.ContainsPoint(a.Point3Index)) shared++;
            return shared == 2;
        }

        internal (float u, float v, float w) GetBarycentricCoordinates(EPAPolytopeFace face)
        {
            var closestPoint = face.Normal * face.DistanceFromOrigin;
            var point1 = _points[face.Point1Index].DifferencePoint;
            var point2 = _points[face.Point2Index].DifferencePoint;
            var point3 = _points[face.Point3Index].DifferencePoint;
            
            var vec1 = point2 - point1;
            var vec2 = point3 - point1;
            var vec3 = closestPoint - point1;


            var dot11 = Vector3.Dot(vec1, vec1);
            var dot12 = Vector3.Dot(vec1, vec2);
            var dot22 = Vector3.Dot(vec2, vec2);
            var dot31 = Vector3.Dot(vec3, vec1);
            var dot32 = Vector3.Dot(vec3, vec2);

            var denominator = dot11 * dot22 - dot12 * dot12;

            if (denominator < vec1.sqrMagnitude * vec2.sqrMagnitude * EPABarycentricCoordinatesDenominatorPrecision)
            {
                return (-1, -1, -1);
            }

            var v = (dot22 * dot31 - dot12 * dot32) / denominator;
            var w = (dot11 * dot32 - dot12 * dot31) / denominator;
            var u = 1f - v - w;
            
            return (u, v, w);
        }
    }
}
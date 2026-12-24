using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SBS.Collisions
{
    internal struct EPAPolytope
    {
        private const float EPAFaceVisibilityPrecision = 0.00001f;
        
        private readonly List<EPAPolytopeFace> _faces;
        private readonly List<SimplexPoint> _points;
        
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
                EPAPolytopeFace.Create(0, 1, 2, points, true, out var valid1),
                EPAPolytopeFace.Create(0, 3, 1, points, true, out var valid2),
                EPAPolytopeFace.Create(0, 2, 3, points, true, out var valid3),
                EPAPolytopeFace.Create(1, 3, 2, points, true, out var valid4)
            };
            
            valid = valid1 && valid2 && valid3 && valid4;
            
            return new EPAPolytope(faces, points);
        }

        internal EPAPolytopeFace GetClosestFace()
        {
            var minFace = _faces[0];
            for (var i = 1; i < _faces.Count; i++)
            {
                if (_faces[i].DistanceFromOrigin < minFace.DistanceFromOrigin)
                    minFace = _faces[i];
            }
            
            return minFace;
        }

        internal bool AddNewPoint(SimplexPoint point)
        {
            var horizonEdges = new List<EPAPolytopeHorizonEdge>();

            for (var i = _faces.Count - 1; i >= 0; i--)
            {
                var face = _faces[i];
                if (!IsFaceVisible(face, point))
                    continue;

                AddHorizonEdge(horizonEdges, face.Point1Index, face.Point2Index);
                AddHorizonEdge(horizonEdges, face.Point2Index, face.Point3Index);
                AddHorizonEdge(horizonEdges, face.Point3Index, face.Point1Index);

                _faces.RemoveAt(i);
            }

            if (horizonEdges.Count < 3)
            {
                //Debug.LogError($"EPA horizon edges are invalid.\nRemaining faces: {_faces.Count}");
                return false;
            }

            if (_faces.Count == 0)
            {
                //Debug.LogError("EPA all faces were removed.");
                return false;
            }

            //Debug.LogError("EPA edges: " + string.Join(", ", horizonEdges.Select(e => $"{e.Point1} -> {e.Point2}")));
            //Debug.LogError("EPA faces: " + string.Join(", ", _faces.Select(e => $"{e.Point1Index} -> {e.Point2Index} -> {e.Point3Index}")));

            var newPointIndex = _points.Count;
            _points.Add(point);

            foreach (var edge in horizonEdges)
            {
                var point1 = _points[edge.Point1].DifferencePoint;
                var point2 = _points[edge.Point2].DifferencePoint;
                var point3 = _points[newPointIndex].DifferencePoint;
                
                var cross = Vector3.Cross(point2 - point1, point3 - point1);
                var distance = Vector3.Dot(cross.normalized, point1);
                
                var newFace = EPAPolytopeFace.Create(edge.Point1, edge.Point2, newPointIndex, _points, false, out var valid);
                if (!valid)
                {
                    Debug.LogError(
                        $"Edge: {edge.Point1} -> {edge.Point2}\n" +
                        $"P1: {point1}\n" +
                        $"P2: {point2}\n" +
                        $"New point: {point3}\n" +
                        $"Cross: {cross}\n" +
                        $"Distance: {distance}");
                    return false;
                }

                _faces.Add(newFace);
            }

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
        
        private bool IsFaceVisible(EPAPolytopeFace face, SimplexPoint point)
        {
            var local = point.DifferencePoint - _points[face.Point1Index].DifferencePoint;
            return Vector3.Dot(local, face.Normal) > EPAFaceVisibilityPrecision;
        }
    }
}
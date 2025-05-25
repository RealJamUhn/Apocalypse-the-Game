using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(LineRenderer))]
public class BulletTrail : MonoBehaviour
{
    private LineRenderer lineRenderer;
    private List<Vector3> points = new List<Vector3>();
    public float pointSpacing = 0.1f;
    private Vector3 lastPoint;

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lastPoint = transform.position;
        AddPoint(lastPoint);
    }

    void Update()
    {
        if (Vector3.Distance(transform.position, lastPoint) >= pointSpacing)
        {
            AddPoint(transform.position);
        }
    }

    void AddPoint(Vector3 point)
    {
        points.Add(point);
        lineRenderer.positionCount = points.Count;
        lineRenderer.SetPositions(points.ToArray());
        lastPoint = point;
    }
}

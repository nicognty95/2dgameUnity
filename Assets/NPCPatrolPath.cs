using System.Collections.Generic;
using UnityEngine;

public class NPCPatrolPath : MonoBehaviour
{
    [System.Serializable]
    public class Waypoint
    {
        public Transform point;
        [Min(0f)] public float waitSeconds = 0f;
    }

    [Header("Waypoints (in order)")]
    public List<Waypoint> waypoints = new List<Waypoint>();

    [Header("Loop")]
    public bool loop = true;
    public bool pingPong = false;

    [Header("Gizmos")]
    public bool drawGizmos = true;
    public float gizmoRadius = 0.1f;

    private void OnDrawGizmos()
    {
        if (!drawGizmos || waypoints == null || waypoints.Count == 0) return;

        Gizmos.color = Color.yellow;

        for (int i = 0; i < waypoints.Count; i++)
        {
            var w = waypoints[i];
            if (w == null || w.point == null) continue;

            Gizmos.DrawSphere(w.point.position, gizmoRadius);

            // lignes
            int next = i + 1;
            if (next < waypoints.Count && waypoints[next].point != null)
                Gizmos.DrawLine(w.point.position, waypoints[next].point.position);

            // boucle
            if (loop && !pingPong && i == waypoints.Count - 1 && waypoints[0].point != null)
                Gizmos.DrawLine(w.point.position, waypoints[0].point.position);
        }
    }
}

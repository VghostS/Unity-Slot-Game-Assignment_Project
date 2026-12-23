using System.Collections;
using UnityEngine;

public class CasinoWaiter : MonoBehaviour
{
    [System.Serializable]
    public class ServeRoute
    {
        public string spotName;
        // Waypoints from the bar to the table/machine.
        public Transform[] waypoints;
    }

    [Header("Locations")]
    [SerializeField] private Transform barPoint;
    [SerializeField] private ServeRoute[] routes;

    [Header("Movement & Timing")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private Vector2 barWaitRange = new Vector2(2f, 5f);
    [SerializeField] private Vector2 serveWaitRange = new Vector2(2f, 4f);

    [Header("Simple Walk Feel (Works with 1-frame sprites)")]
    [SerializeField] private float walkBobHeight = 0.06f;
    [SerializeField] private float walkBobSpeed = 12f;

    private SpriteRenderer sr;
    private int lastRouteIndex = -1;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        if (barPoint != null)
            transform.position = barPoint.position;

        StartCoroutine(WaiterLoop());
    }

    private IEnumerator WaiterLoop()
    {
        if (barPoint == null || routes == null || routes.Length == 0) yield break;

        while (true)
        {
            // 1. Wait by the bar counter (picking up drinks)
            yield return new WaitForSeconds(Random.Range(barWaitRange.x, barWaitRange.y));

            // 2. Pick a random route (avoid repeating the exact same spot twice in a row)
            int index = PickRandomRoute();
            Transform[] pts = routes[index].waypoints;
            if (pts == null || pts.Length == 0) continue;

            // 3. Walk from bar -> corners -> destination
            for (int i = 0; i < pts.Length; i++)
                yield return MoveTo(pts[i].position);

            // 4. Pause at the table / slot machine to serve
            yield return new WaitForSeconds(Random.Range(serveWaitRange.x, serveWaitRange.y));

            // 5. Walk back along the same waypoints in reverse to the bar
            for (int i = pts.Length - 2; i >= 0; i--)
                yield return MoveTo(pts[i].position);

            yield return MoveTo(barPoint.position);
        }
    }

    private IEnumerator MoveTo(Vector3 target)
    {
        Vector3 pos = transform.position;
        float bobTimer = 0f;

        while (Vector3.Distance(pos, target) > 0.02f)
        {
            Vector3 dir = (target - pos).normalized;

            // Flip sprite horizontally based on walking direction
            if (sr != null && Mathf.Abs(dir.x) > 0.05f)
                sr.flipX = dir.x < 0f;

            pos = Vector3.MoveTowards(pos, target, moveSpeed * Time.deltaTime);
            bobTimer += Time.deltaTime * walkBobSpeed;

            // Subtle vertical hop so even a static single-frame sprite looks like it's walking
            float bob = Mathf.Abs(Mathf.Sin(bobTimer)) * walkBobHeight;
            transform.position = pos + Vector3.up * bob;

            yield return null;
        }

        transform.position = target;
    }

    private int PickRandomRoute()
    {
        if (routes.Length == 1) return 0;

        int next;
        do { next = Random.Range(0, routes.Length); }
        while (next == lastRouteIndex);

        lastRouteIndex = next;
        return next;
    }

    // Draws all routes in the Scene
    private void OnDrawGizmosSelected()
    {
        if (barPoint == null || routes == null) return;

        Gizmos.color = Color.yellow;
        foreach (var route in routes)
        {
            if (route.waypoints == null || route.waypoints.Length == 0) continue;

            Vector3 prev = barPoint.position;
            foreach (var wp in route.waypoints)
            {
                if (wp == null) continue;
                Gizmos.DrawLine(prev, wp.position);
                Gizmos.DrawSphere(wp.position, 0.1f);
                prev = wp.position;
            }
        }
    }
}
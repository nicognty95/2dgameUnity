using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class NPCWalker8Dir : MonoBehaviour
{
    [Header("Path")]
    [SerializeField] private NPCPatrolPath path;
    [SerializeField] private float moveSpeed = 2.5f;
    [SerializeField] private float arriveDistance = 0.05f;

    [Header("Behavior")]
    [SerializeField] private bool startOnPlay = true;
    [SerializeField] private bool faceMoveDirectionWhenIdle = true;



    [Header("Animation")]
    [SerializeField] private float walkFps = 10f;

    [System.Serializable]
    public class DirectionAnim
    {
        public string name;
        public Sprite[] walkFrames;
    }

    [Header("Walk Frames (8 directions)")]
    public DirectionAnim north;
    public DirectionAnim northEast;
    public DirectionAnim east;
    public DirectionAnim southEast;
    public DirectionAnim south;
    public DirectionAnim southWest;
    public DirectionAnim west;
    public DirectionAnim northWest;

    private bool isPaused;
    private bool wasRunning;


    private SpriteRenderer sr;

    private int index = 0;
    private int dirStep = 1; // pour pingpong
    private bool isMoving;
    private Vector2 lastDir = Vector2.down;

    private float animTimer;
    private int frameIndex;

    private Coroutine routine;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        SetIdleSpriteFromDirection(lastDir);
    }

    public void Pause()
    {
        if (isPaused) return;
        isPaused = true;

        // On mémorise si on était en train de marcher
        wasRunning = (routine != null);

        // Stoppe net la coroutine
        StopWalking();
    }

    public void Resume()
    {
        if (!isPaused) return;
        isPaused = false;

        // On redémarre seulement si ça tournait avant
        if (wasRunning)
            StartWalking();
    }


    private void Start()
    {
        if (startOnPlay)
            StartWalking();
    }

    public void StartWalking()
    {
        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(WalkRoutine());
    }

    public void StopWalking()
    {
        if (routine != null) StopCoroutine(routine);
        routine = null;
        isMoving = false;
        SetIdleSpriteFromDirection(lastDir);
    }

    private IEnumerator WalkRoutine()
    {
        if (path == null || path.waypoints == null || path.waypoints.Count == 0)
            yield break;

        // Sécurité : si index hors limites
        index = Mathf.Clamp(index, 0, path.waypoints.Count - 1);

        while (true)
        {
            var w = path.waypoints[index];
            if (w == null || w.point == null)
            {
                // passe au prochain si waypoint invalide
                if (!AdvanceIndex()) yield break;
                continue;
            }

            // Déplacement vers waypoint
            while (Vector2.Distance(transform.position, w.point.position) > arriveDistance)
            {
                Vector2 toTarget = ((Vector2)w.point.position - (Vector2)transform.position);
                Vector2 moveDir = toTarget.normalized;

                isMoving = true;
                lastDir = moveDir;

                transform.position += (Vector3)(moveDir * moveSpeed * Time.deltaTime);

                UpdateAnimation();
                yield return null;
            }

            // Arrivé
            isMoving = false;
            if (faceMoveDirectionWhenIdle)
                SetIdleSpriteFromDirection(lastDir);

            // Pause
            if (w.waitSeconds > 0f)
            {
                float t = 0f;
                while (t < w.waitSeconds)
                {
                    // Idle pendant l'attente
                    SetIdleSpriteFromDirection(lastDir);
                    t += Time.deltaTime;
                    yield return null;
                }
            }

            // Next waypoint
            if (!AdvanceIndex())
                yield break;
        }
    }

    private bool AdvanceIndex()
    {
        int count = path.waypoints.Count;

        if (path.pingPong)
        {
            index += dirStep;

            if (index >= count)
            {
                dirStep = -1;
                index = count - 2;
            }
            else if (index < 0)
            {
                dirStep = 1;
                index = 1;
            }

            // si pingpong avec 1 seul point, stop
            if (count < 2) return false;
            return true;
        }

        // loop simple
        index++;

        if (index >= count)
        {
            if (path.loop)
            {
                index = 0;
                return true;
            }
            return false; // fin
        }

        return true;
    }

    private void UpdateAnimation()
    {
        var anim = GetAnimFromDirection(lastDir);
        if (anim == null || anim.walkFrames == null || anim.walkFrames.Length == 0) return;

        if (!isMoving)
        {
            frameIndex = 0;
            animTimer = 0f;
            sr.sprite = anim.walkFrames[0];
            return;
        }

        float frameDuration = 1f / Mathf.Max(1f, walkFps);
        animTimer += Time.deltaTime;

        while (animTimer >= frameDuration)
        {
            animTimer -= frameDuration;
            frameIndex = (frameIndex + 1) % anim.walkFrames.Length;
        }

        sr.sprite = anim.walkFrames[frameIndex];
    }

    private void SetIdleSpriteFromDirection(Vector2 dir)
    {
        var anim = GetAnimFromDirection(dir);
        if (anim != null && anim.walkFrames != null && anim.walkFrames.Length > 0)
            sr.sprite = anim.walkFrames[0];
    }

    private DirectionAnim GetAnimFromDirection(Vector2 dir)
    {
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        if (angle < 0) angle += 360f;

        if (angle >= 337.5f || angle < 22.5f) return east;
        if (angle >= 22.5f && angle < 67.5f) return northEast;
        if (angle >= 67.5f && angle < 112.5f) return north;
        if (angle >= 112.5f && angle < 157.5f) return northWest;
        if (angle >= 157.5f && angle < 202.5f) return west;
        if (angle >= 202.5f && angle < 247.5f) return southWest;
        if (angle >= 247.5f && angle < 292.5f) return south;
        return southEast;
    }
}

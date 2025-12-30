using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class TopDown8DirWalkAnimator : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private bool useRigidbody = true;

    [Header("Sprint")]
    [SerializeField] private float sprintMultiplier = 1.6f;
    [SerializeField] private float sprintAnimMultiplier = 1.3f;

    [Header("Jump (Top-Down Hop)")]
    [SerializeField] private KeyCode jumpKey = KeyCode.Space;
    [SerializeField] private float jumpDuration = 0.25f;
    [SerializeField] private float jumpHeight = 0.25f;

    [Tooltip("If true: keeps the movement direction from jump start for the whole hop.")]
    [SerializeField] private bool lockMoveDirectionDuringJump = true;

    [Tooltip("If enabled, disables the player's Collider2D during the hop.")]
    [SerializeField] private bool disableColliderDuringJump = false;

    [Header("Visual Root (recommended: child 'Visual')")]
    [SerializeField] private Transform visualRoot;

    [Header("Animation")]
    [SerializeField] private float walkFps = 10f;

    [Tooltip("Idle FPS used only if idleFrames are set for the direction.")]
    [SerializeField] private float idleFps = 4f;

    [System.Serializable]
    public class DirectionAnim
    {
        public string name;
        [Header("Walk")]
        public Sprite[] walkFrames;

        [Header("Idle (optional)")]
        public Sprite[] idleFrames; // si vide -> fallback sur walkFrames[0]
    }

    [Header("Frames (8 directions)")]
    public DirectionAnim north;
    public DirectionAnim northEast;
    public DirectionAnim east;
    public DirectionAnim southEast;
    public DirectionAnim south;
    public DirectionAnim southWest;   // optionnel si tu utilises flipX
    public DirectionAnim west;        // optionnel si tu utilises flipX
    public DirectionAnim northWest;   // optionnel si tu utilises flipX

    private bool flipX;

    private SpriteRenderer sr;
    private Rigidbody2D rb;
    private Collider2D col;

    private Vector2 lastDir = Vector2.down;
    private bool isMoving;
    private bool isSprinting;

    // Timers séparés walk/idle pour éviter les sauts de frame
    private float walkTimer;
    private int walkFrameIndex;

    private float idleTimer;
    private int idleFrameIndex;

    // Jump state
    private bool isJumping;
    private float jumpTimer;
    private Vector3 baseVisualLocalPos;

    // Movement lock during jump
    private Vector2 jumpMoveDir;
    private bool jumpWasMoving;
    private bool jumpWasSprinting;

    // Pour détecter changement d'état (reset timers proprement)
    private bool prevMoving;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();

        if (visualRoot == null)
            visualRoot = sr.transform;

        baseVisualLocalPos = visualRoot.localPosition;

        if (useRigidbody && rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
        }

        SetIdleSpriteFromDirection(lastDir);
    }

    private void Update()
    {
        Vector2 rawInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        Vector2 inputDir = rawInput.sqrMagnitude > 0.001f ? rawInput.normalized : Vector2.zero;

        bool wantsToMove = inputDir != Vector2.zero;
        bool wantsSprint = (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) && wantsToMove;

        // Déclenchement saut
        if (!isJumping && Input.GetKeyDown(jumpKey))
        {
            StartJump(inputDir, wantsToMove, wantsSprint);
        }

        // Si on verrouille la direction pendant le saut, on utilise jumpMoveDir pour le mouvement
        Vector2 moveDir = (isJumping && lockMoveDirectionDuringJump && jumpWasMoving) ? jumpMoveDir : inputDir;
        bool sprintNow = (isJumping && lockMoveDirectionDuringJump) ? jumpWasSprinting : wantsSprint;

        prevMoving = isMoving;

        isMoving = moveDir != Vector2.zero;
        isSprinting = sprintNow;

        if (isMoving)
            lastDir = moveDir;

        float speed = moveSpeed * (isSprinting ? sprintMultiplier : 1f);

        // Déplacement si pas Rigidbody
        if (!useRigidbody)
        {
            transform.position += (Vector3)(moveDir * speed * Time.deltaTime);
        }

        UpdateJumpVisual();
        UpdateAnimation();
    }

    private void FixedUpdate()
    {
        if (!useRigidbody || rb == null) return;

        Vector2 rawInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        Vector2 inputDir = rawInput.sqrMagnitude > 0.001f ? rawInput.normalized : Vector2.zero;

        Vector2 moveDir = (isJumping && lockMoveDirectionDuringJump && jumpWasMoving) ? jumpMoveDir : inputDir;
        bool sprintNow = (isJumping && lockMoveDirectionDuringJump) ?
            jumpWasSprinting :
            ((Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) && inputDir != Vector2.zero);

        float speed = moveSpeed * (sprintNow ? sprintMultiplier : 1f);
        rb.velocity = moveDir * speed;
    }

    private void StartJump(Vector2 currentInputDir, bool wasMoving, bool wasSprinting)
    {
        isJumping = true;
        jumpTimer = 0f;

        baseVisualLocalPos = visualRoot.localPosition;

        jumpWasMoving = wasMoving;
        jumpWasSprinting = wasSprinting;
        jumpMoveDir = (wasMoving ? currentInputDir : lastDir);

        if (disableColliderDuringJump && col != null)
            col.enabled = false;
    }

    private void EndJump()
    {
        isJumping = false;

        visualRoot.localPosition = baseVisualLocalPos;

        if (disableColliderDuringJump && col != null)
            col.enabled = true;
    }

    private void UpdateJumpVisual()
    {
        if (!isJumping) return;

        jumpTimer += Time.deltaTime;
        float t = Mathf.Clamp01(jumpTimer / Mathf.Max(0.01f, jumpDuration));

        float height = 4f * t * (1f - t) * jumpHeight;

        visualRoot.localPosition = baseVisualLocalPos + new Vector3(0f, height, 0f);

        if (t >= 1f)
            EndJump();
    }

    private void UpdateAnimation()
    {
        var anim = GetAnimFromDirection(lastDir);
        if (anim == null)
            return;

        // Appliquer le flip, y compris en idle
        sr.flipX = flipX;

        // Reset timers quand on change moving <-> idle, pour éviter “pop”
        if (prevMoving != isMoving)
        {
            walkTimer = 0f;
            walkFrameIndex = 0;
            idleTimer = 0f;
            idleFrameIndex = 0;
        }

        if (!isMoving)
        {
            // IDLE: si idleFrames renseignées -> boucle, sinon fallback sur première frame de walk
            if (anim.idleFrames != null && anim.idleFrames.Length > 0)
            {
                float frameDuration = 1f / Mathf.Max(1f, idleFps);
                idleTimer += Time.deltaTime;

                while (idleTimer >= frameDuration)
                {
                    idleTimer -= frameDuration;
                    idleFrameIndex = (idleFrameIndex + 1) % anim.idleFrames.Length;
                }

                sr.sprite = anim.idleFrames[idleFrameIndex];
            }
            else if (anim.walkFrames != null && anim.walkFrames.Length > 0)
            {
                sr.sprite = anim.walkFrames[0];
            }

            return;
        }

        // WALK: boucle
        if (anim.walkFrames == null || anim.walkFrames.Length == 0)
            return;

        float fps = walkFps * (isSprinting ? sprintAnimMultiplier : 1f);
        float frameDurationWalk = 1f / Mathf.Max(1f, fps);

        walkTimer += Time.deltaTime;

        while (walkTimer >= frameDurationWalk)
        {
            walkTimer -= frameDurationWalk;
            walkFrameIndex = (walkFrameIndex + 1) % anim.walkFrames.Length;
        }

        sr.sprite = anim.walkFrames[walkFrameIndex];
    }

    private void SetIdleSpriteFromDirection(Vector2 dir)
    {
        var anim = GetAnimFromDirection(dir);

        if (anim == null) return;

        sr.flipX = flipX;

        if (anim.idleFrames != null && anim.idleFrames.Length > 0)
            sr.sprite = anim.idleFrames[0];
        else if (anim.walkFrames != null && anim.walkFrames.Length > 0)
            sr.sprite = anim.walkFrames[0];
    }

    private DirectionAnim GetAnimFromDirection(Vector2 dir)
    {
        flipX = false;

        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        if (angle < 0) angle += 360f;

        // EAST
        if (angle >= 337.5f || angle < 22.5f)
            return east;

        // NORTH-EAST
        if (angle >= 22.5f && angle < 67.5f)
            return northEast;

        // NORTH
        if (angle >= 67.5f && angle < 112.5f)
            return north;

        // NORTH-WEST = miroir de NORTH-EAST
        if (angle >= 112.5f && angle < 157.5f)
        {
            flipX = true;
            return northEast;
        }

        // WEST = miroir de EAST
        if (angle >= 157.5f && angle < 202.5f)
        {
            flipX = true;
            return east;
        }

        // SOUTH-WEST = miroir de SOUTH-EAST
        if (angle >= 202.5f && angle < 247.5f)
        {
            flipX = true;
            return southEast;
        }

        // SOUTH
        if (angle >= 247.5f && angle < 292.5f)
            return south;

        // SOUTH-EAST
        return southEast;
    }
}

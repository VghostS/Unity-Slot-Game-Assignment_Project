using System;
using System.Collections;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    public bool diagonalMove = true;

    [SerializeField] private float hopDuration = 0.2f;
    [SerializeField] private float hopHeight = 0.35f;

    // External scripts (like SlotMachineInteractable) check this to avoid triggering interactions mid-hop or while seated.
    public bool CanMove { get; private set; } = true;

    private Rigidbody2D rb;
    private Animator anim;
    private Collider2D col;

    private Vector2 moveInput;
    private Vector2 lastDir = Vector2.down;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        col = GetComponent<Collider2D>();
    }

    private void Update()
    {
        if (!CanMove) return;

        // GetAxisRaw gives  -1/0/1 input without Unity's default smoothing delay.
        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        // When diagonal movement is disabled, horizontal input takes priority over vertical.
        if (!diagonalMove && x != 0) y = 0;

        // Normalize so diagonal speed matches cardinal speed (prevents ~1.41x faster diagonal movement).
        moveInput = new Vector2(x, y).normalized;

        // Only update lastDir while moving so the Idle Blend Tree keeps facing the last walked direction.
        bool isMoving = moveInput != Vector2.zero;
        if (isMoving) lastDir = moveInput;

        SetAnim(isMoving, lastDir);
    }

    private void FixedUpdate()
    {
        // simple movement using Rigidbody2D velocity; no forces or acceleration applied.
        if (CanMove) rb.linearVelocity = moveInput * moveSpeed;
    }

    public void SitOnSeat(Vector3 seatPos, Vector2 faceDir, Action onSeated = null)
    {
        if (!CanMove) return;

        CanMove = false;
        moveInput = Vector2.zero;
        rb.linearVelocity = Vector2.zero;

        // Switch to Kinematic and disable collisions so the player can hop over solid stool/machine colliders.
        // Side effect: disabling col fires OnTriggerExit2D on nearby triggers, which SlotMachineInteractable intentionally ignores while seated.
        rb.bodyType = RigidbodyType2D.Kinematic;
        col.enabled = false;

        lastDir = faceDir.normalized;
        SetAnim(false, lastDir);

        StartCoroutine(HopTo(seatPos, onSeated));
    }

    public void StandUp(Vector3? exitPos = null, Action onStoodUp = null)
    {
        // go to the exitPos if provided
        StartCoroutine(HopTo(exitPos.Value, () =>
        {
            // Restore physics and movement only after landing back in the walkable aisle.
            rb.bodyType = RigidbodyType2D.Dynamic;
            col.enabled = true;
            CanMove = true;
            onStoodUp?.Invoke();
        }));

    }

    private IEnumerator HopTo(Vector3 target, Action onDone)
    {
        Vector3 start = transform.position;

        for (float t = 0f; t < hopDuration; t += Time.deltaTime)
        {
            float p = t / hopDuration;
            Vector3 pos = Vector3.Lerp(start, target, p);
            // Sin(p * PI) maps progress [0 -> 0.5 -> 1] to [0 -> 1 -> 0], forming a smooth jump arc.
            pos.y += Mathf.Sin(p * Mathf.PI) * hopHeight;
            transform.position = pos;
            yield return null;
        }

        transform.position = target;
        onDone?.Invoke();
    }

    private void SetAnim(bool isMoving, Vector2 dir)
    {
        anim.SetBool("IsMoving", isMoving);
        anim.SetFloat("MoveX", dir.x);
        anim.SetFloat("MoveY", dir.y);
    }
}
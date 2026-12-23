using UnityEngine;

// Assumes this GameObject has a Collider2D with "Is Trigger = true".
public class SeatInteractable : MonoBehaviour
{
    public enum FacingDirection { Up, Down, Left, Right }
    private static readonly Vector2[] Directions = { Vector2.up, Vector2.down, Vector2.left, Vector2.right };

    [SerializeField] private Transform seatPoint;
    [SerializeField] private Transform exitPoint;
    [SerializeField] private GameObject promptUI; // e.g., "Press E to Sit"
    [SerializeField] private FacingDirection directionToFace = FacingDirection.Up;

    private PlayerMovement player;
    private bool isSeated;
    private bool canStand;

    private void Start()
    {
        if (promptUI) promptUI.SetActive(false);
    }

    private void Update()
    {
        if (!player) return;

        if (!isSeated && player.CanMove && Input.GetKeyDown(KeyCode.E))
            EnterSeat();
        else if (isSeated && canStand && (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(KeyCode.Escape)))
            ExitSeat();
    }

    private void EnterSeat()
    {
        isSeated = true;
        canStand = false;
        if (promptUI) promptUI.SetActive(false);

        // Allow standing up only after the hop-on animation finishes
        player.SitOnSeat(seatPoint.position, Directions[(int)directionToFace], () => canStand = true);
    }

    private void ExitSeat()
    {
        canStand = false;
        var seatedPlayer = player;
        player = null;

        Vector3 exitPos = exitPoint.position;
        seatedPlayer.StandUp(exitPos, () => isSeated = false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isSeated || !other.CompareTag("Player")) return;

        player = other.GetComponent<PlayerMovement>();
        if (promptUI) promptUI.SetActive(true);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        // Ignore the exit triggered when SitOnSeat() disables the player's Collider2D
        if (isSeated || !other.CompareTag("Player")) return;

        player = null;
        if (promptUI) promptUI.SetActive(false);
    }
}
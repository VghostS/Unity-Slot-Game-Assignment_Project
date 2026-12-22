using UnityEngine;

public class SlotMachineInteractable : MonoBehaviour
{
    public enum FacingDirection { Up, Down, Left, Right }

    // for sitting, player character faces the seat's forward direction.
    private static readonly Vector2[] Directions = { Vector2.up, Vector2.down, Vector2.left, Vector2.right };

    [SerializeField] private Transform seatPoint;
    [SerializeField] private Transform exitPoint;
    [SerializeField] private GameObject promptUI;
    [SerializeField] private FacingDirection directionToFace = FacingDirection.Up;
    [SerializeField] private SlotMachineController slotMachineController;

    private PlayerMovement player;
    private bool isSeated;

    private void Start()
    {
        if (promptUI) promptUI.SetActive(false);
        if (slotMachineController) slotMachineController.gameObject.SetActive(false);
    }

    private void Update()
    {
        // This disables the player from moving while seated, so we only allow the player to sit if they are not already seated and can move.
        if (!isSeated && player && player.CanMove && Input.GetKeyDown(KeyCode.E))
            EnterSeat();
    }

    private void EnterSeat()
    {
        isSeated = true;
        if (promptUI) promptUI.SetActive(false);

        // Wait for the hop-on callback from the playerMovement script before opening the slot machine UI so the player cannot immediately exit mid-hop.
        player.SitOnSeat(seatPoint.position, Directions[(int)directionToFace], () =>
        {
            if (slotMachineController) slotMachineController.OpenMachine(this);
        });
    }

    public void ExitSeat()
    {
        if (!isSeated || !player) return;

        // Cache reference and clear player immediately so re-enabling the player's collider after landing
        // cleanly re-triggers OnTriggerEnter2D to show the prompt again if they stay in range.
        var seatedPlayer = player;
        player = null;

        if (slotMachineController) slotMachineController.gameObject.SetActive(false);

        Vector3 exitPos = exitPoint.position; //to the exit point if assigned
        // Release isSeated only after the stand-up hop finishes so the player cannot re-sit mid-hop.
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
        //SitOnSeat() disables the player's Collider2D, which makes Unity fire OnTriggerExit2D.
        // Guarding with isSeated ignores that false exit so the player reference stays valid until ExitSeat().
        if (isSeated || !other.CompareTag("Player")) return;

        player = null;
        if (promptUI) promptUI.SetActive(false);
    }
}
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SlotMachineController : MonoBehaviour
{
    [Header("References")]
    // Must contain at least 3 reels, and every reel's icons array and
    // must follow the exact index order: 0 = 7, 1 = Cherry, 2 = Bell, 3 = Bar.
    [SerializeField] private SlotReel[] reels;
    [SerializeField] private PlayerWallet playerWallet;
    [SerializeField] private TMP_Text statusText;

    [Header("Buttons")]
    [SerializeField] private Button bet10Button;
    [SerializeField] private Button bet50Button;
    [SerializeField] private Button bet100Button;
    [SerializeField] private Button exitButton;

    [Header("Lever")]
    [SerializeField] private Button leverButton;
    [SerializeField] private GameObject leverUpVisual;
    [SerializeField] private GameObject leverDownVisual;
    [SerializeField] private float leverDownDuration = 0.35f;

    [Header("Spin & Payouts (Order: 7, Cherry, Bell, Bar)")]
    [SerializeField] private float firstReelDuration = 1.2f;
    [SerializeField] private float stopDelayBetweenReels = 0.5f;
    [SerializeField] private int extraLoops = 3;
    public int payOutMultiplier = 3;

    private SlotMachineInteractable activeMachine;

    // Two-flag state machine enforcing: Idle -> Bet Placed (isReadyToPull) -> Spinning (isSpinning) -> Idle.
    private bool isSpinning;
    private bool isReadyToPull;
    private int finishedReels;
    private int currentBet;

    private void OnEnable()
    {
        // Reset lever pose on open in case the panel was disabled mid-animation previously.
        SetLeverVisual(false);
        RefreshButtons();
    }

    private void Update()
    {
        // Block Escape mid-spin so players cannot cancel a losing roll or desync reel coroutines.
        if (!isSpinning && Input.GetKeyDown(KeyCode.Escape))
            ExitMachine();

    }

    // Stores the calling world machine so multiple machines can share this single UI panel.
    public void OpenMachine(SlotMachineInteractable machine)
    {
        activeMachine = machine;
        isReadyToPull = false;
        currentBet = 0;

        gameObject.SetActive(true);
        SetStatus("Place your bet!");
        RefreshButtons();
    }

    // Wired to Bet button OnClick(int) events; deducts gold up front before the lever is pulled just like irl.
    public void PlaceBet(int betAmount)
    {
        if (isSpinning || isReadyToPull || !playerWallet.TrySpend(betAmount)) return;

        currentBet = betAmount;
        isReadyToPull = true;
        SetStatus("Pull the Lever");
        RefreshButtons();
    }

    public void PullLever()
    {
        if (!isReadyToPull || isSpinning) return;

        isReadyToPull = false;
        isSpinning = true;
        finishedReels = 0;

        StartCoroutine(PullLeverAnim());
        SetStatus("Good luck...");
        RefreshButtons();

        for (int i = 0; i < reels.Length; i++)
        {
            int target = Random.Range(0, reels[i].SymbolCount);
            // Stagger both duration and loop count by reel index so reels stop left-to-right at a consistent speed.
            reels[i].SpinTo(target, firstReelDuration + i * stopDelayBetweenReels, extraLoops + i, OnReelStopped);
        }
    }

    public void ExitMachine()
    {
        if (isSpinning) return;

        // Refund the wager if the player placed a bet and chose to leave before pulling the lever.
        if (isReadyToPull)
        {
            playerWallet.AddGold(currentBet);
            currentBet = 0;
            isReadyToPull = false;
        }

        if (activeMachine != null)
        {
            activeMachine.ExitSeat();
            activeMachine = null;
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

    // triggers win/loose evaluation after the final reel finishes stopping.
    private void OnReelStopped()
    {
        if (++finishedReels < reels.Length) return;

        isSpinning = false;
        CheckWin();
        currentBet = 0;
        RefreshButtons();
    }

    private void CheckWin()
    {
        // 3 reel match
        int r0 = reels[0].CurrentIndex;
        bool allMatch = r0 == reels[1].CurrentIndex && r0 == reels[2].CurrentIndex;

        if (allMatch)
        {
            int payout = currentBet * payOutMultiplier;
            playerWallet.AddGold(payout);
            
            SetStatus("JACKPOT! " + " 3x " + currentBet + "G : "  + payout +"G");
            // SetStatus("JACKPOT!" + payOutMultiplier+"x "+currentBet +" : "+ payout+"G");
        }
        else
        {
            // Assumes 10 G is the minimum bet tier.
            SetStatus(playerWallet.CurrentGold < 10 ? "Out of Gold!" : "No win. Try again!");
        }
    }

    private IEnumerator PullLeverAnim()
    {
        SetLeverVisual(true);
        yield return new WaitForSeconds(leverDownDuration);
        SetLeverVisual(false);
    }

    private void SetLeverVisual(bool isDown)
    {
        leverUpVisual.SetActive(!isDown);
        leverDownVisual.SetActive(isDown);
    }

    private void SetStatus(string msg)
    {
        if (statusText != null) statusText.text = msg;
    }

    private void RefreshButtons()
    {
        int gold = playerWallet.CurrentGold;
        bool canBet = !isSpinning && !isReadyToPull;

        //For the bet amount place buttons
        bet10Button.interactable = canBet && gold >= 10;
        bet50Button.interactable = canBet && gold >= 50;
        bet100Button.interactable = canBet && gold >= 100;
        leverButton.interactable = !isSpinning && isReadyToPull;
        exitButton.interactable = !isSpinning;
    }
}
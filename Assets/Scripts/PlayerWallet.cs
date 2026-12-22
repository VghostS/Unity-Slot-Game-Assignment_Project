using System;
using UnityEngine;

public class PlayerWallet : MonoBehaviour
{
    [SerializeField] private int startingGold = 100;

    public int CurrentGold { get; private set; }

    // just so any listener (WalletUI, shops, etc.) reacts automatically on balance changes.
    public event Action<int> OnGoldChanged;

    private void Awake()
    {
        CurrentGold = startingGold;
    }

    private void Start()
    {
        OnGoldChanged?.Invoke(CurrentGold); // Broadcast in Start (after listeners have subscribed in OnEnable) to sync initial UI state.

    }

    public bool HasEnough(int amount) => CurrentGold >= amount;

    // always check-and-deduct to prevent negative balances and avoids callers needing a separate HasEnough() check.
    public bool TrySpend(int amount)
    {
        if (CurrentGold < amount) return false;

        CurrentGold -= amount;
        OnGoldChanged?.Invoke(CurrentGold);
        return true;
    }

    public void AddGold(int amount)
    {
        CurrentGold += amount;
        OnGoldChanged?.Invoke(CurrentGold);
    }
}
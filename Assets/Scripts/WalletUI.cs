using TMPro;
using UnityEngine;

public class WalletUI : MonoBehaviour
{
    [SerializeField] private PlayerWallet playerWallet;
    [SerializeField] private TMP_Text goldText;

    private void OnEnable()
    {
        if (playerWallet != null)
            playerWallet.OnGoldChanged += UpdateDisplay;
    }

    private void OnDisable()
    {
        if (playerWallet != null)
            playerWallet.OnGoldChanged -= UpdateDisplay;
    }

    private void Start()
    {
        if (playerWallet != null)
            UpdateDisplay(playerWallet.CurrentGold);
    }

    private void UpdateDisplay(int amount)
    {
        if (goldText != null)
            goldText.text = $"{amount} G";
    }
}
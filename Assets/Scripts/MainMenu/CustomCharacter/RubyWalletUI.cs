
using UnityEngine;
using TMPro;

public class RubyWalletUI : MonoBehaviour
{
    [Header("UI REFERENCES")]
    [SerializeField] private TMP_Text rubyAmountText;

    private void Start()
    {
        if (RubyWallet.Instance == null)
        {
            Debug.LogError(
                "No existe RubyWalletManager en la escena."
            );
            return;
        }

        RubyWallet.Instance.OnRubiesChanged += UpdateDisplay;

        // Mostrar cantidad actual.
        UpdateDisplay(
            RubyWallet.Instance.CurrentRubies
        );
    }

    private void OnDestroy()
    {
        if (RubyWallet.Instance != null)
        {
            RubyWallet.Instance.OnRubiesChanged -= UpdateDisplay;
        }
    }

    // =====================================
    // ACTUALIZAR CONTADOR
    // =====================================

    private void UpdateDisplay(int amount)
    {
        if (rubyAmountText == null)
            return;

        rubyAmountText.text = amount.ToString();
    }
}


using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerClassInfoPanel : MonoBehaviour
{
    [Header("REFERENCES")]
    [SerializeField] private PlayerClassGacha classGacha;

    [Header("BUTTONS")]
    [SerializeField] private Button infoButton;
    [SerializeField] private Button closeButton;

    [Header("PURCHASE")]
    [SerializeField] private Button purchaseButton;
    [SerializeField] private TMP_Text purchaseButtonText;
    [SerializeField] private TMP_Text rubyPriceText;

    [Header("PURCHASE COLORS")]
    [SerializeField] private Color availableColor = Color.white;
    [SerializeField] private Color acquiredColor = Color.gray;

    [Header("INFO PANEL")]
    [SerializeField] private GameObject infoPanel;

    [Header("CLASS INFORMATION")]
    [SerializeField] private Image classIcon;
    [SerializeField] private TMP_Text classNameText;
    [SerializeField] private TMP_Text rarityText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private TMP_Text attributesText;

    private PlayerArchetype currentArchetype;

    private void Awake()
    {
        if (infoPanel != null)
            infoPanel.SetActive(false);
    }

    private void Start()
    {
        if (infoButton != null)
            infoButton.onClick.AddListener(ShowClassInfo);

        if (closeButton != null)
            closeButton.onClick.AddListener(ClosePanel);

        if (purchaseButton != null)
            purchaseButton.onClick.AddListener(BuyPermanentClass);
    }

    private void OnDestroy()
    {
        if (infoButton != null)
            infoButton.onClick.RemoveListener(ShowClassInfo);

        if (closeButton != null)
            closeButton.onClick.RemoveListener(ClosePanel);

        if (purchaseButton != null)
            purchaseButton.onClick.RemoveListener(BuyPermanentClass);
    }

    // =====================================
    // MOSTRAR INFORMACIÓN DE LA CLASE ACTUAL
    // =====================================

    public void ShowClassInfo()
    {
        if (classGacha == null)
        {
            Debug.LogError("PlayerClassGacha no está asignado.");
            return;
        }

        if (classGacha.IsRolling)
        {
            Debug.LogWarning("Espera a que termine el Gacha.");
            return;
        }

        ShowClassInfoFor(classGacha.SelectedClass);
    }

    // =====================================
    // MOSTRAR INFORMACIÓN DE UNA CLASE CONCRETA
    // =====================================

    public void ShowClassInfoFor(PlayerArchetype archetype)
    {
        if (archetype == null)
        {
            Debug.LogWarning("No se recibió ninguna clase para mostrar.");
            return;
        }

        currentArchetype = archetype;

        UpdateInformation(currentArchetype);
        UpdatePurchaseUI();

        if (infoPanel != null)
            infoPanel.SetActive(true);
    }

    // =====================================
    // ACTUALIZAR INFORMACIÓN
    // =====================================

    private void UpdateInformation(PlayerArchetype archetype)
    {
        if (classIcon != null)
        {
            classIcon.sprite = archetype.classIcon;
            classIcon.enabled = archetype.classIcon != null;
        }

        if (classNameText != null)
        {
            classNameText.text = archetype.archetypeName;
            classNameText.color = archetype.classNameColor;
        }

        if (rarityText != null)
            rarityText.text = "Rareza: " + archetype.rarity;

        if (descriptionText != null)
            descriptionText.text = archetype.description;

        if (attributesText != null)
        {
            attributesText.text =
                "VELOCIDAD: " +
                archetype.moveSpeed.ToString("0.##") +

                "\nACELERACIÓN: " +
                archetype.acceleration.ToString("0.##") +

                "\nDECELERACIÓN: " +
                archetype.deceleration.ToString("0.##") +

                "\nGRAVEDAD: " +
                archetype.gravity.ToString("0.##") +

                "\nFUERZA DE SALTO: " +
                archetype.jumpForce.ToString("0.##") +

                "\nSALTOS MÁXIMOS: " +
                archetype.maxJumps +

                "\nVIDA MÁXIMA: " +
                archetype.maxHealth +

                "\nESCUDO MÁXIMO: " +
                archetype.maxShield;
        }
    }

    // =====================================
    // ACTUALIZAR BOTÓN DE COMPRA
    // =====================================

    private void UpdatePurchaseUI()
    {
        if (currentArchetype == null)
            return;

        bool alreadyOwned =
            PlayerClassOwnership.IsOwned(currentArchetype);

        if (rubyPriceText != null)
        {
            rubyPriceText.text = alreadyOwned
                ? "Clase desbloqueada"
                : currentArchetype.rubyPrice + " Rubíes";
        }

        if (purchaseButtonText != null)
        {
            purchaseButtonText.text = alreadyOwned
                ? "ADQUIRIDO"
                : "COMPRAR PERMANENTE";
        }

        if (purchaseButton != null)
        {
            purchaseButton.interactable = !alreadyOwned;

            Image buttonImage =
                purchaseButton.targetGraphic as Image;

            if (buttonImage != null)
            {
                buttonImage.color = alreadyOwned
                    ? acquiredColor
                    : availableColor;
            }
        }
    }

    // =====================================
    // COMPRAR CLASE PERMANENTE
    // =====================================

    public void BuyPermanentClass()
    {
        if (currentArchetype == null)
            return;

        if (PlayerClassOwnership.IsOwned(currentArchetype))
        {
            UpdatePurchaseUI();
            return;
        }

        if (RubyWallet.Instance == null)
        {
            Debug.LogError("No se encontró RubyWallet en la escena.");
            return;
        }

        int price = currentArchetype.rubyPrice;

        if (price < 0)
        {
            Debug.LogError("El precio de la clase no puede ser negativo.");
            return;
        }

        if (price > 0)
        {
            bool paymentSuccessful =
                RubyWallet.Instance.SpendRubies(price);

            if (!paymentSuccessful)
            {
                Debug.LogWarning(
                    "No tienes suficientes Rubíes para comprar esta clase."
                );
                return;
            }
        }

        PlayerClassOwnership.UnlockClass(currentArchetype);

        Debug.Log(
            "COMPRA EXITOSA: " +
            currentArchetype.archetypeName +
            " | PRECIO: " + price + " Rubíes"
        );

        UpdatePurchaseUI();
    }

    // =====================================
    // CERRAR PANEL
    // =====================================

    public void ClosePanel()
    {
        if (infoPanel != null)
            infoPanel.SetActive(false);
    }
}

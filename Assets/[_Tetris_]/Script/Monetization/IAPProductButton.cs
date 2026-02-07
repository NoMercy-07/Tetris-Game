using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.Purchasing;

public class IAPProductButton : MonoBehaviour
{
    public string productID;
    public TextMeshProUGUI priceText;
    public Button buyButton;
    public Transform iconPosition;

    void Start()
    {
        buyButton.onClick.AddListener(OnBuyClicked);
        IAPManager.IAPInitializedEvent += UpdateUI;
        UpdateUI();
    }

    void OnDestroy()
    {
        IAPManager.IAPInitializedEvent -= UpdateUI;
    }

    void UpdateUI()
    {
        if (IAPManager.Instance == null) return;

        Product product = IAPManager.Instance.GetProductByID(productID);
        if (product != null && product.availableToPurchase)
        {
            priceText.text = product.metadata.localizedPriceString;
            buyButton.interactable = true;
        }
        else
        {
            priceText.text = "Loading...";
            buyButton.interactable = false;
        }
    }

    void OnBuyClicked()
    {
        IAPManager.Instance.BuyProduct(productID , iconPosition);
    }
}

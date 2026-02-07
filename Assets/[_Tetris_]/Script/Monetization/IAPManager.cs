using System.Numerics;
using UnityEngine;
using UnityEngine.Purchasing;

public class IAPManager : MonoBehaviour, IStoreListener
{
    public static IAPManager Instance;

    private static IStoreController storeController;
    private static IExtensionProvider storeExtensionProvider;
    public static event System.Action IAPInitializedEvent;

    Transform StartPos;

    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        InitializePurchasing();
    }

    public void InitializePurchasing()
    {
        if (IsInitialized()) return;

        var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());

        foreach (var product in IAPProductCatalog.products)
        {
            builder.AddProduct(product.Key, product.Value);
        }

        UnityPurchasing.Initialize(this, builder);
    }

    private bool IsInitialized() 
    {
        return storeController != null && storeExtensionProvider != null;
    }

    public Product GetProductByID(string productId)
    {
        if (storeController != null)
            return storeController.products.WithID(productId);
        return null;
    }  

    public void BuyProduct(string productId , Transform animationPos)
    {
        StartPos = animationPos;

        if (!IsInitialized())
        {
            Debug.LogError("IAP not initialized.");
            return;
        }

        Product product = storeController.products.WithID(productId);

        if (product != null && product.availableToPurchase)
        {
            Debug.Log($"Purchasing product {product.definition.id}");
            storeController.InitiatePurchase(product);
        }
        else
        {
            Debug.LogError($"Product {productId} not found or not available for purchase.");
        }
    }

    public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
    {
        Debug.Log("IAP Initialized");
        storeController = controller;
        storeExtensionProvider = extensions;
        IAPInitializedEvent?.Invoke();
    }

    public void OnInitializeFailed(InitializationFailureReason error, string message)
    {
        Debug.LogError($"IAP Initialization Failed: {error} - {message}");
    }

    [System.Obsolete]
    public void OnInitializeFailed(InitializationFailureReason error)
    {
        Debug.LogError($"[OBSOLETE] IAP Initialization Failed: {error}");
    }

    public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
    {
        string id = args.purchasedProduct.definition.id;
        Debug.Log($"Purchase successful: {id}");

        if (id == IAPProductCatalog.REMOVE_ADS)
        {
            Debug.Log("Remove Ads Purchased");
        }
        else if (id.StartsWith("coins_"))
        {
            CoinManager.Instance.targetPosition = CoinManager.Instance.StorePanelTarget.position;

            string coinAmountStr = id.Replace("coins_", "");
            if (BigInteger.TryParse(coinAmountStr, out BigInteger coinAmount))
            {
                Debug.Log($"Add {coinAmount} coins to player wallet");
                UnityEngine.Vector3 startPos = StartPos.position;

                CoinManager.Instance.AddCoinsAnimated(startPos, coinAmount);
            }
            else
            {
                Debug.LogWarning("Coin amount not parsable in product ID.");
            }
        }

        return PurchaseProcessingResult.Complete;
    }

    public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
    {
        Debug.LogError($"Purchase failed: {product.definition.id}, Reason: {failureReason}");
    }
}

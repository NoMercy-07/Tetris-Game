using UnityEngine.Purchasing;

public static class IAPProductCatalog
{
    // Product IDs
    public static readonly string REMOVE_ADS = "remove_ads";

    public static readonly string COINS_100 = "coins_100";
    public static readonly string COINS_250 = "coins_250";
    public static readonly string COINS_500 = "coins_500";
    public static readonly string COINS_1000 = "coins_1000";
    public static readonly string COINS_2000 = "coins_2000";
    public static readonly string COINS_5000 = "coins_5000";

    // Map product IDs to their types
    public static readonly System.Collections.Generic.Dictionary<string, ProductType> products = new System.Collections.Generic.Dictionary<string, ProductType>()
    {
        { REMOVE_ADS, ProductType.NonConsumable },

        { COINS_100, ProductType.Consumable },
        { COINS_250, ProductType.Consumable },
        { COINS_500, ProductType.Consumable },
        { COINS_1000, ProductType.Consumable },
        { COINS_2000, ProductType.Consumable },
        { COINS_5000, ProductType.Consumable },
    };
}

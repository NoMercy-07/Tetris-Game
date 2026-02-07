using UnityEngine;
using TMPro;
using DG.Tweening;
using System.Collections.Generic;
using System.Numerics;

public class CoinManager : MonoBehaviour
{
    public TextMeshProUGUI notEnoughCoinsText;

    [Header("UI References")]
    [SerializeField] TMP_Text Coins;
    [SerializeField] TMP_Text CoinsForStore;
    [SerializeField] TMP_Text CoinsForProfile;
    [SerializeField] TMP_Text CoinsForAV;
    [SerializeField] TMP_Text CoinsForBG;
    [SerializeField] TMP_Text CoinsForBL;

    [Header("Animation")]
    [SerializeField] GameObject animatedCoinPrefab;
    [SerializeField] Transform animatedCoinParent;
    [SerializeField] public Transform HomePanelTarget;
    [SerializeField] public Transform StorePanelTarget;
    [SerializeField] int maxCoins = 20;
    [SerializeField] float minAnimDuration = 0.5f;
    [SerializeField] float maxAnimDuration = 1.5f;
    [SerializeField] Ease easeType = Ease.OutQuad;
    [SerializeField] float spread = 2f;

    private static readonly string CoinsKey = "PlayerCoins";
    private Queue<GameObject> coinsQueue = new Queue<GameObject>();
    public UnityEngine.Vector3 targetPosition;
    private BigInteger coins = BigInteger.Zero;

    public static CoinManager Instance;

    void Awake()
    {
        Instance = this;
        targetPosition = HomePanelTarget.position;
        PrepareCoins();
        LoadCoins();
    }

    void PrepareCoins()
    {
        for (int i = 0; i < maxCoins; i++)
        {
            GameObject coin = Instantiate(animatedCoinPrefab , animatedCoinParent);
            coin.SetActive(false);
            coinsQueue.Enqueue(coin);
        }
    }

    public void AddCoinsAnimated(UnityEngine.Vector3 startPos, BigInteger amount)
    {
        AnimateCoins(startPos, (int)Mathf.Min((float)amount, maxCoins));
        AddCoins(amount);
    }

    void AnimateCoins(UnityEngine.Vector3 startPos, int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            if (coinsQueue.Count == 0) continue;

            GameObject coin = coinsQueue.Dequeue();
            coin.SetActive(true);
            coin.transform.position = startPos + new UnityEngine.Vector3(Random.Range(-spread, spread), 0, 0);
             
            float duration = Random.Range(minAnimDuration, maxAnimDuration);
            coin.transform.DOMove(targetPosition, duration)
                .SetEase(easeType)
                .OnComplete(() =>
                {
                    AudioManager.instance.Play(SoundNames.Coin);

                    coin.SetActive(false);
                    coinsQueue.Enqueue(coin);
                });
        }

        targetPosition = HomePanelTarget.position;
    }

    public void AddCoins(BigInteger amount)
    {
        coins += amount;
        SaveCoins();
    }

    public bool SpendCoins(BigInteger amount)
    {
        if (coins >= amount)
        {
            coins -= amount;
            SaveCoins();
            return true;
        }
        return false;
    }

    public BigInteger GetCoins() => coins;
    public bool CanAfford(BigInteger amount) => coins >= amount;

    void SaveCoins()
    {
        PlayerPrefs.SetString(CoinsKey, coins.ToString());
        PlayerPrefs.Save();

        string formatted = BigNumberFormatter.FormatNumber(coins);
        Coins.text = formatted;
        CoinsForStore.text = formatted;
        CoinsForProfile.text = formatted;
        CoinsForAV.text = formatted;
        CoinsForBG.text = formatted;
        CoinsForBL.text = formatted;
    }

    void LoadCoins()
    {
        string saved = PlayerPrefs.GetString(CoinsKey, "");

        if (string.IsNullOrEmpty(saved))
        {
            coins = new BigInteger(1000000);
            PlayerPrefs.SetString(CoinsKey, coins.ToString());
            PlayerPrefs.Save();
        }
        else
        {
            BigInteger.TryParse(saved, out coins);
        }

        string formatted = BigNumberFormatter.FormatNumber(coins);
        Coins.text = formatted;
        CoinsForStore.text = formatted;
        CoinsForProfile.text = formatted;
        CoinsForAV.text = formatted;
        CoinsForBG.text = formatted;
        CoinsForBL.text = formatted;
    }
}

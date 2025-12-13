using UnityEngine;
using TMPro;

public class CurrencyManager : MonoBehaviour
{
    public static CurrencyManager Instance;

    public int currency = 0;
    public TMP_Text currencyText;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        UpdateUI();
    }

    public void AddCurrency(int amount)
    {
        currency += amount;
        UpdateUI();
        Debug.Log("Currency: " + currency);
    }

    public bool Spend(int amount)
    {
        if (currency < amount) return false;
        currency -= amount;
        UpdateUI();
        return true;
    }

    void UpdateUI()
    {
        if (currencyText != null)
            currencyText.text = $"Money: {currency}";
    }
}
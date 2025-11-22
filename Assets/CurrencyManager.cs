using UnityEngine;

public class CurrencyManager : MonoBehaviour
{
    public static CurrencyManager Instance;

    public int currency = 100;

    void Awake()
    {
        Instance = this;
    }

    public void AddCurrency(int amount)
    {
        currency += amount;
        Debug.Log("Currency: " + currency);
    }
}
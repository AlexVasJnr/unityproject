using UnityEngine;
using System.Collections.Generic;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    // Stores card names (strings)
    public List<string> collectedCards = new List<string>();

    void Awake()
    {
        // Singleton protection
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void AddCard(string cardName)
    {
        if (string.IsNullOrEmpty(cardName))
        {
            Debug.LogWarning("Tried to add empty card to inventory.");
            return;
        }

        collectedCards.Add(cardName);
        Debug.Log("Added card to inventory: " + cardName);
    }

    public bool HasCard(string cardName)
    {
        return collectedCards.Contains(cardName);
    }

    public void ClearInventory()
    {
        collectedCards.Clear();
        Debug.Log("Inventory cleared.");
    }
}
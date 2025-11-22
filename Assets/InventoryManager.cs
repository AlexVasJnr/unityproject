using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance;

    public List<string> ownedCards = new List<string>();

    void Awake()
    {
        Instance = this;
    }

    public void AddCard(string card)
    {
        ownedCards.Add(card);
        Debug.Log("Added card to inventory: " + card);
    }
}
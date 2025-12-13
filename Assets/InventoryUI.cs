using UnityEngine;
using TMPro;

public class InventoryUI : MonoBehaviour
{
    public GameObject inventoryPanel;
    public Transform inventoryListContainer;
    public GameObject inventoryItemPrefab;

    public void OpenInventory()
    {
        inventoryPanel.SetActive(true);
        Refresh();
    }

    public void CloseInventory()
    {
        inventoryPanel.SetActive(false);
    }

    public void Refresh()
    {
        for (int i = inventoryListContainer.childCount - 1; i >= 0; i--)
            Destroy(inventoryListContainer.GetChild(i).gameObject);

        if (InventoryManager.Instance == null)
        {
            Debug.LogError("InventoryManager.Instance is missing.");
            return;
        }

        var cards = InventoryManager.Instance.collectedCards;

        for (int i = 0; i < cards.Count; i++)
        {
            GameObject row = Instantiate(inventoryItemPrefab, inventoryListContainer);
            TMP_Text t = row.GetComponentInChildren<TMP_Text>();
            if (t != null) t.text = cards[i];
        }
    }
}
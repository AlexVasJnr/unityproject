using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("House Popup Panel")]
    public GameObject housePopupPanel;
    public Image houseImage;
    public TMP_Text houseName;
    public TMP_Text descriptionText;
    public Button actionButton;

    [Header("Question Panel")]
    public GameObject questionPanel;
    public TMP_Text questionText;
    public Button answer1;
    public Button answer2;
    public Button answer3;
    public Button answer4;

    [Header("Shop")]
    public GameObject shopPanel;
    public Transform packListContainer;
    public GameObject packButtonPrefab;
    public TMP_Text resultsText;

    [Header("Simple Pack Popup")]
    public GameObject packPopupPanel;
    public Image packCardImage;
    public TMP_Text packPopupText;

    private HouseInfo currentHouse;
    public List<HouseInfo> unlockedPacks = new List<HouseInfo>();

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (housePopupPanel != null) housePopupPanel.SetActive(false);
        if (questionPanel != null) questionPanel.SetActive(false);
        if (shopPanel != null) shopPanel.SetActive(false);
        if (packPopupPanel != null) packPopupPanel.SetActive(false);
    }

    public void OpenHousePopup(HouseInfo info)
    {
        currentHouse = info;

        houseImage.sprite = info.houseImage;
        houseName.text = info.houseName;
        descriptionText.text = info.description;

        housePopupPanel.SetActive(true);

        actionButton.onClick.RemoveAllListeners();
        actionButton.onClick.AddListener(OpenSecondaryPanel);

        if (!unlockedPacks.Contains(info))
        {
            unlockedPacks.Add(info);
            CreatePackButton(info);
            Debug.Log("Unlocked pack: " + info.packName);
        }
    }

    public void CloseHousePopup()
    {
        housePopupPanel.SetActive(false);
    }

    public void OpenSecondaryPanel()
    {
        housePopupPanel.SetActive(false);
        questionPanel.SetActive(true);

        questionText.text = currentHouse.question;

        answer1.GetComponentInChildren<TMP_Text>().text = currentHouse.answer1;
        answer2.GetComponentInChildren<TMP_Text>().text = currentHouse.answer2;
        answer3.GetComponentInChildren<TMP_Text>().text = currentHouse.answer3;
        answer4.GetComponentInChildren<TMP_Text>().text = currentHouse.answer4;

        answer1.onClick.RemoveAllListeners();
        answer2.onClick.RemoveAllListeners();
        answer3.onClick.RemoveAllListeners();
        answer4.onClick.RemoveAllListeners();

        answer1.onClick.AddListener(() => CheckAnswer(1));
        answer2.onClick.AddListener(() => CheckAnswer(2));
        answer3.onClick.AddListener(() => CheckAnswer(3));
        answer4.onClick.AddListener(() => CheckAnswer(4));
    }

    public void CheckAnswer(int picked)
    {
        if (picked == currentHouse.correctAnswerIndex)
        {
            CurrencyManager.Instance.AddCurrency(+20);
            Debug.Log("Correct! +20 currency.");
        }
        else
        {
            CurrencyManager.Instance.AddCurrency(-20);
            Debug.Log("Wrong! -20 currency.");
        }

        questionPanel.SetActive(false);
        housePopupPanel.SetActive(false);
        currentHouse = null;
    }

    public void OpenShop()
    {
        shopPanel.SetActive(true);
    }

    public void CloseShop()
    {
        shopPanel.SetActive(false);
    }

    public void CreatePackButton(HouseInfo info)
    {
        GameObject btnObj = Instantiate(packButtonPrefab, packListContainer);
        btnObj.SetActive(true);

        Button btn = btnObj.GetComponent<Button>();
        TMP_Text txt = btnObj.GetComponentInChildren<TMP_Text>();

        txt.text = info.packName;

        btn.onClick.RemoveAllListeners();
        btn.onClick.AddListener(() => OpenPack(info));
    }

    public void OpenPack(HouseInfo house)
    {
        if (house == null)
        {
            Debug.LogError("OpenPack called with null house.");
            return;
        }

        if (house.packCards == null)
        {
            Debug.LogError("PackCards not assigned for house: " + house.houseName);
            return;
        }

        if (packPopupPanel == null || packPopupText == null || packCardImage == null)
        {
            Debug.LogError("Pack popup UI references are not assigned in UIManager.");
            return;
        }

        CardDatabase db = house.packCards;

        if (db.uncommonCards.Count == 0 || db.rareCards.Count == 0 || db.epicCards.Count == 0 || db.legendaryCards.Count == 0)
        {
            Debug.LogError("One or more rarity lists are empty in CardDatabase: " + db.name);
            return;
        }

        int roll = Random.Range(1, 101);

        string rarity;
        string rarityColor;
        string card;

        if (roll <= 60)
        {
            rarity = "Uncommon";
            rarityColor = "#3DFF57";
            card = db.uncommonCards[Random.Range(0, db.uncommonCards.Count)];
        }
        else if (roll <= 85)
        {
            rarity = "Rare";
            rarityColor = "#3DA5FF";
            card = db.rareCards[Random.Range(0, db.rareCards.Count)];
        }
        else if (roll <= 97)
        {
            rarity = "Epic";
            rarityColor = "#B03DFF";
            card = db.epicCards[Random.Range(0, db.epicCards.Count)];
        }
        else
        {
            rarity = "Legendary";
            rarityColor = "#FFD34D";
            card = db.legendaryCards[Random.Range(0, db.legendaryCards.Count)];
        }

        if (InventoryManager.Instance == null)
        {
            Debug.LogError("InventoryManager.Instance is missing in the scene.");
            return;
        }

        InventoryManager.Instance.AddCard(card);

        string displayText =
            $"Opened <b>{house.packName}</b>\n" +
            $"<color={rarityColor}><b>{rarity}</b></color>\n" +
            $"<b>{card}</b>";

        StopCoroutine(nameof(ShowPackForSeconds));
        StartCoroutine(ShowPackForSeconds(null, displayText));
    }

    private IEnumerator ShowPackForSeconds(Sprite cardSprite, string text)
    {
        packCardImage.sprite = cardSprite;
        packPopupText.text = text;

        packPopupPanel.SetActive(true);

        yield return new WaitForSeconds(5f);

        packPopupPanel.SetActive(false);
    }
}
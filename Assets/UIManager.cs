using UnityEngine;
using UnityEngine.UI;
using TMPro;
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

    private HouseInfo currentHouse;
    public List<HouseInfo> unlockedPacks = new List<HouseInfo>();


    void Awake()
    {
        Instance = this;

        housePopupPanel.SetActive(false);
        questionPanel.SetActive(false);
        shopPanel.SetActive(false);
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

        // PACK UNLOCK SYSTEM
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

        // Close question panel
        questionPanel.SetActive(false);

        // Close house panel (in case it's still active)
        housePopupPanel.SetActive(false);

        // Optionally clear current house reference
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

        btn.onClick.AddListener(() => OpenPack(info));
    }



    public void OpenPack(HouseInfo house)
    {
        CardDatabase db = house.packCards;

        int roll = Random.Range(1, 101);
        string rarity = "";
        string card = "";

        if (roll <= 60)
        {
            rarity = "Uncommon";
            card = db.uncommonCards[Random.Range(0, db.uncommonCards.Count)];
        }
        else if (roll <= 85)
        {
            rarity = "Rare";
            card = db.rareCards[Random.Range(0, db.rareCards.Count)];
        }
        else if (roll <= 97)
        {
            rarity = "Epic";
            card = db.epicCards[Random.Range(0, db.epicCards.Count)];
        }
        else
        {
            rarity = "Legendary";
            card = db.legendaryCards[Random.Range(0, db.legendaryCards.Count)];
        }

        InventoryManager.Instance.AddCard(card);

        resultsText.text =
            $"Opened <b>{house.packName}</b>\n" +
            $"<color=yellow>{rarity}:</color> {card}";
    }
}
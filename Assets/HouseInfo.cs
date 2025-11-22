using UnityEngine;

public class HouseInfo : MonoBehaviour
{
    public string houseName;
    public string description;
    public Sprite houseImage;

    [Header("Question System")]
    [TextArea] public string question;
    public string answer1, answer2, answer3, answer4;
    public int correctAnswerIndex;

    [Header("Pack Unlock")]
    public string packName;
    public CardDatabase packCards;   // specific card pool for THIS house
}
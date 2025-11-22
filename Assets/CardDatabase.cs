using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CardDatabase", menuName = "Cards/Database")]
public class CardDatabase : ScriptableObject
{
    public List<string> uncommonCards;
    public List<string> rareCards;
    public List<string> epicCards;
    public List<string> legendaryCards;
}
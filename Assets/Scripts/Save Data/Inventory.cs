using UnityEngine;

[CreateAssetMenu(fileName = "Inventory", menuName = "Scriptable Objects/Inventory")]
public class Inventory : ScriptableObject
{
    public int numManaCrystals = 0;
    public int numScrap = 0;
    public bool hasClock  = false;

    public enum Material{
        ManaCrystal,
        Scrap,
    }
}

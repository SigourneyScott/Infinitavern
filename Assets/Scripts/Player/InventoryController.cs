using UnityEngine;

public class InventoryController : MonoBehaviour
{
    public static InventoryController instance { get; private set; }
    [SerializeField] public Inventory inventory;

    private void Start()
    {
        if (instance != null && instance != this) Destroy(this);
        else instance = this;

        inventory.numManaCrystals = 0;
        inventory.numScrap = 0;
    }

    public void UpdateMaterialAmount(Inventory.Material materialType, int amount)
    {
        switch (materialType)
        {
            case Inventory.Material.ManaCrystal:
                inventory.numManaCrystals += amount;
                break;
            case Inventory.Material.Scrap:
                inventory.numScrap += amount;
                break;
            default:
                throw new System.Exception(materialType + " is not a valid material type");
        }
    }
}

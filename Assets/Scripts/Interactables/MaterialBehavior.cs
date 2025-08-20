using UnityEngine;

public class MaterialBehavior : MonoBehaviour
{
    [SerializeField] Inventory.Material materialType;

    public void Collect()
    {
        InventoryController.instance.UpdateMaterialAmount(materialType, 1);
        Destroy(gameObject);
    }
}

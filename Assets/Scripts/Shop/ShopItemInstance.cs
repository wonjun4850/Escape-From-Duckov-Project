
using UnityEngine;

[System.Serializable]
public class ShopItemInstance
{
    private BaseItemDataSO itemData;
    private int currentStock;
    private int initStock;
    private int bundleAmount;

    public BaseItemDataSO ItemData => itemData;
    public int CurrentStock => currentStock;
    public int InitStock => initStock;
    public int BundleAmount => bundleAmount;
    public event System.Action OnStockChanged;
    public int TotalPrice => itemData != null ? Mathf.CeilToInt(itemData.ItemPrice * bundleAmount * 1.5f) : 0;
    public float TotalWeight => itemData != null ? itemData.ItemWeight * bundleAmount : 0f;
    public float MaxUse
    {
        get
        {
            return itemData is ConsumableItemDataSO consumable ? consumable.ReusableCount : 0;
        }
    }

    public ShopItemInstance(BaseItemDataSO itemData, int currentStock, int initStock, int bundleAmount = 1)
    {
        this.itemData = itemData;
        this.currentStock = currentStock;
        this.initStock = initStock;
        this.bundleAmount = bundleAmount;
    }

    public void Restock()
    {
        currentStock = initStock;
        OnStockChanged?.Invoke();
    }

    public void Decrease()
    {
        if (currentStock <= 0)
        {
            return;
        }

        currentStock--;
        OnStockChanged?.Invoke();
    }

    public bool IsSoldOut()
    {
        return currentStock <= 0;
    }
}
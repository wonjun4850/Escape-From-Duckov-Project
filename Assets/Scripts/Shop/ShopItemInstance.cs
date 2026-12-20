
[System.Serializable]
public class ShopItemInstance
{
    private BaseItemDataSO itemData;
    private int currentStock;
    private int initStock;

    public BaseItemDataSO ItemData => itemData;
    public int CurrentStock => currentStock;
    public int InitStock => initStock;

    public ShopItemInstance(BaseItemDataSO itemData, int currentStock, int initStock)
    {
        this.itemData = itemData;
        this.currentStock = currentStock;
        this.initStock = initStock;
    }

    public void Restock()
    {
        currentStock = initStock;
    }

    public void Decrease()
    {
        if (currentStock > 0)
        {
            currentStock--;
        }
    }

    public bool IsSoldOut()
    {
        return currentStock <= 0;
    }
}
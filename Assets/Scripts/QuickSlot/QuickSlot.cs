
public class QuickSlot
{
    #region 내부 변수
    private ItemInstance _itemInstance;
    #endregion

    #region 프로퍼티
    public ItemInstance ItemInstance => _itemInstance;
    #endregion

    #region 외부 호출 함수
    public void RegisterItem(ItemInstance item)
    {
        _itemInstance = item;
    }

    public void UnregisterItem()
    {
        _itemInstance = null;
    }

    public bool IsSameItem(ItemInstance item)
    {
        return ReferenceEquals(_itemInstance, item);
    }
    #endregion
}

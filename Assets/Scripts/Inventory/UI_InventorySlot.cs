public class UI_InventorySlot : UI_SlotBase
{
    #region 내부 변수
    private UI_Inventory _inventoryUI;
    #endregion

    protected override void OnQuickMoveItem()
    {
        _inventoryUI?.QuickMoveItem(SlotIndex);
    }

    #region 외부 호출 함수
    public void ClearSlot()
    {
        ClearBaseSlot();
    }

    public void SetInventoryUI(UI_Inventory inventoryUI)
    {
        _inventoryUI = inventoryUI;
    }
    #endregion
}
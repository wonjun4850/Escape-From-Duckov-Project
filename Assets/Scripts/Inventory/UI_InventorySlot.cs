public class UI_InventorySlot : UI_SlotBase
{
    #region 인스펙터

    #endregion

    #region 내부 변수
    private UI_Inventory _inventoryUI;
    #endregion

    protected override void OnCtrlClick()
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
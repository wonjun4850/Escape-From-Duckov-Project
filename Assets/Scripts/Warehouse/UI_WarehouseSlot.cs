using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_WarehouseSlot : UI_SlotBase
{
    #region 인스펙터

    #endregion

    #region 내부 변수
    private WarehouseManager _warehouseManager;
    #endregion

    protected override void OnCtrlClick()
    {
        if (_warehouseManager == null)
        {
            return;
        }

        _warehouseManager.AutoAddItem(SlotCollection, SlotIndex);
    }

    #region 외부 호출 함수
    public void ClearSlot()
    {
        ClearBaseSlot();
    }

    public void SetWarehouseManager(WarehouseManager warehouseManager)
    {
        _warehouseManager = warehouseManager;
    }
    #endregion
}

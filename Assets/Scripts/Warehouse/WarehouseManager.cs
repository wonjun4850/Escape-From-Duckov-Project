using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WarehouseManager : MonoBehaviour
{
    #region 인스펙터
    [Header("참조")]
    [SerializeField] private UI_Warehouse _uiWarehouse;

    [Header("테스트 아이템")]
    [SerializeField] private BaseItemDataSO _testItemData1;
    [SerializeField] private BaseItemDataSO _testItemData2;
    [SerializeField] private BaseItemDataSO _testItemData3;
    [SerializeField] private BaseItemDataSO _testItemData4;
    [SerializeField] private BaseItemDataSO _testItemData5;
    [SerializeField] private BaseItemDataSO _testItemData6;
    #endregion

    #region 내부 변수
    private Player _player;
    #endregion

    private void OnEnable()
    {
        if (IngameUIManager.Instance != null)
        {
            IngameUIManager.Instance.OnInventoryOpened += InventoryOpened;
            IngameUIManager.Instance.OnInventoryClosed += InventoryClosed;
        }
    }

    private void OnDisable()
    {
        if (IngameUIManager.Instance != null)
        {
            IngameUIManager.Instance.OnInventoryOpened -= InventoryOpened;
            IngameUIManager.Instance.OnInventoryClosed -= InventoryClosed;
        }
    }

    private void InventoryOpened()
    {
        _uiWarehouse.Open();
        IngameUIManager.Instance.SetQuickMoveTarget(_player.Warehouse);
    }

    private void InventoryClosed()
    {
        IngameUIManager.Instance.SetQuickMoveTarget(null);
        _uiWarehouse.Close();
    }

    #region 외부 호출 함수
    public void AutoAddItem(ISlotCollection source, int sourceIndex)
    {
        if (_player == null || _player.Inventory == null || _player.Warehouse == null)
        {
            return;
        }

        ISlotCollection target = null;

        if (ReferenceEquals(source, _player.Inventory))
        {
            target = _player.Warehouse;
        }

        else if (ReferenceEquals(source, _player.Warehouse))
        {
            target = _player.Inventory;
        }

        else
        {
            return;
        }

        if (ItemTransferHandler.Instance == null)
        {
            return;
        }

        ItemTransferHandler.Instance.AutoMoveItem(source, sourceIndex, target);
    }

    public void SetPlayer(Player player)
    {
        _player = player;
        _uiWarehouse.Setup(player.Warehouse);

        // 테스트 아이템
        ItemInstance testItem1 = new ItemInstance(_testItemData1, 1, 0f, true);
        ItemInstance testItem2 = new ItemInstance(_testItemData2, 1, 0f, true);
        ItemInstance testItem3 = new ItemInstance(_testItemData3, 1, 0f, true);
        ItemInstance testItem4 = new ItemInstance(_testItemData4, 1, 0f, true);
        ItemInstance testItem5 = new ItemInstance(_testItemData5, 1, 5f, true);
        ItemInstance testItem6 = new ItemInstance(_testItemData6, 7777, 0f, true);
        player.Warehouse.SetItem(0, testItem1);
        player.Warehouse.SetItem(1, testItem2);
        player.Warehouse.SetItem(2, testItem3);
        player.Warehouse.SetItem(3, testItem4);
        player.Warehouse.SetItem(4, testItem5);
        player.Warehouse.SetItem(5, testItem6);
    }
    #endregion
}
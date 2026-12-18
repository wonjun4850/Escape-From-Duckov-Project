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
    [SerializeField] private BaseItemDataSO _testItemData7;
    [SerializeField] private BaseItemDataSO _testItemData8;
    [SerializeField] private BaseItemDataSO _testItemData9;
    [SerializeField] private BaseItemDataSO _testItemData10;

    [SerializeField] private BaseItemDataSO _testItemData11;
    [SerializeField] private BaseItemDataSO _testItemData12;
    [SerializeField] private BaseItemDataSO _testItemData13;
    [SerializeField] private BaseItemDataSO _testItemData14;
    [SerializeField] private BaseItemDataSO _testItemData15;
    [SerializeField] private BaseItemDataSO _testItemData16;
    [SerializeField] private BaseItemDataSO _testItemData17;
    [SerializeField] private BaseItemDataSO _testItemData18;
    [SerializeField] private BaseItemDataSO _testItemData19;
    [SerializeField] private BaseItemDataSO _testItemData20;

    [SerializeField] private BaseItemDataSO _testItemData21;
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
        ItemInstance testItem7 = new ItemInstance(_testItemData7, 1, 0f, true);
        ItemInstance testItem8 = new ItemInstance(_testItemData8, 1, 0f, true);
        ItemInstance testItem9 = new ItemInstance(_testItemData9, 1, 0f, true);
        ItemInstance testItem10 = new ItemInstance(_testItemData10, 1, 0f, true);

        ItemInstance testItem11 = new ItemInstance(_testItemData11, 1, 0f, true);
        ItemInstance testItem12 = new ItemInstance(_testItemData12, 1, 0f, true);
        ItemInstance testItem13 = new ItemInstance(_testItemData13, 1, 0f, true);
        ItemInstance testItem14 = new ItemInstance(_testItemData14, 1, 0f, true);
        ItemInstance testItem15 = new ItemInstance(_testItemData15, 1, 0f, true);
        ItemInstance testItem16 = new ItemInstance(_testItemData16, 1, 0f, true);
        ItemInstance testItem17 = new ItemInstance(_testItemData17, 1, 0f, true);
        ItemInstance testItem18 = new ItemInstance(_testItemData18, 1, 0f, true);
        ItemInstance testItem19 = new ItemInstance(_testItemData19, 1, 0f, true);
        ItemInstance testItem20 = new ItemInstance(_testItemData20, 1, 0f, true);

        ItemInstance testItem21 = new ItemInstance(_testItemData21, 200, 0f, true);

        player.Warehouse.SetItem(0, testItem1);
        player.Warehouse.SetItem(1, testItem2);
        player.Warehouse.SetItem(2, testItem3);
        player.Warehouse.SetItem(3, testItem4);
        player.Warehouse.SetItem(4, testItem5);
        player.Warehouse.SetItem(5, testItem6);
        player.Warehouse.SetItem(6, testItem7);
        player.Warehouse.SetItem(7, testItem8);
        player.Warehouse.SetItem(8, testItem9);
        player.Warehouse.SetItem(9, testItem10);

        player.Warehouse.SetItem(10, testItem11);
        player.Warehouse.SetItem(11, testItem12);
        player.Warehouse.SetItem(12, testItem13);
        player.Warehouse.SetItem(13, testItem14);
        player.Warehouse.SetItem(14, testItem15);
        player.Warehouse.SetItem(15, testItem16);
        player.Warehouse.SetItem(16, testItem17);
        player.Warehouse.SetItem(17, testItem18);
        player.Warehouse.SetItem(18, testItem19);
        player.Warehouse.SetItem(19, testItem20);

        player.Warehouse.SetItem(20, testItem21);
    }
    #endregion
}
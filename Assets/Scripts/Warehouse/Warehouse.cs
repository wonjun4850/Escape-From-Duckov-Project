using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Warehouse : MonoBehaviour, ISlotCollection
{
    #region 인터페이스 구현
    public int SlotCount => _warehouseItems.Count;

    public ItemInstance GetItem(int index)
    {
        if (index < 0 || index >= _warehouseItems.Count)
        {
            return null;
        }

        return _warehouseItems[index];
    }

    public void SetItem(int index, ItemInstance item)
    {
        if (index < 0 || index >= _warehouseItems.Count)
        {
            return;
        }

        _warehouseItems[index] = item;
        OnSlotChanged?.Invoke(index);
    }

    public bool CanSetItem(int index, ItemInstance item)
    {
        return index >= 0 && index < SlotCount;
    }
    #endregion

    #region 인스펙터

    #endregion

    #region 내부 변수
    private List<ItemInstance> _warehouseItems = new List<ItemInstance>();
    public event System.Action<int> OnSlotChanged;
    private int _baseStashSlots;
    #endregion

    #region 프로퍼티
    public IReadOnlyList<ItemInstance> WarehouseItems => _warehouseItems;

    public int UsedSlotCount
    {
        get
        {
            int count = 0;
            for (int i = 0; i < _warehouseItems.Count; i++)
            {
                if (_warehouseItems[i] != null)
                {
                    count++;
                }
            }
            return count;
        }
    }

    public int CashAmount
    {
        get
        {
            int count = 0;
            for (int i = 0; i < _warehouseItems.Count; i++)
            {
                if (_warehouseItems[i] == null || _warehouseItems[i].ItemData == null)
                {
                    continue;
                }

                if (_warehouseItems[i].ItemData.ItemId == "m_cash")
                {
                    count += _warehouseItems[i].Amount;
                }
            }

            return count;
        }
    }

    public bool CanArrange
    {
        get
        {
            bool foundEmptySlot = false;

            foreach (ItemInstance item in _warehouseItems)
            {
                if (item == null)
                {
                    foundEmptySlot = true;
                }

                else if (foundEmptySlot)
                {
                    return true;
                }
            }

            return false;
        }
    }
    #endregion

    #region 외부 호출 함수
    public void Init(int stashSlots)
    {
        _baseStashSlots = stashSlots;

        _warehouseItems.Clear();

        for (int i = 0; i < _baseStashSlots; i++)
        {
            _warehouseItems.Add(null);
        }
    }

    public void AddSlots(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        for (int i = 0; i < amount; i++)
        {
            _warehouseItems.Add(null);
        }
    }

    public void Arrange()
    {
        int nullCount = 0;

        foreach(ItemInstance item in _warehouseItems)
        {
            if (item == null)
            {
                nullCount++;
            }
        }

        _warehouseItems.RemoveAll(item => item == null);

        for(int i = 0; i < nullCount; i++)
        {
            _warehouseItems.Add(null);
        }

        for (int i = 0; i < _warehouseItems.Count; i++)
        {
            OnSlotChanged?.Invoke(i);
        }
    }
    #endregion
}
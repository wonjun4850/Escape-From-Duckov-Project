using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour, ISlotCollection
{
    #region 인터페이스 구현
    public ItemInstance GetItem(int index)
    {
        if (index < 0 || index >= _inventoryItems.Count)
        {
            return null;
        }

        return _inventoryItems[index];
    }

    public void SetItem(int index, ItemInstance item)
    {
        if (index < 0 || index >= _inventoryItems.Count)
        {
            return;
        }

        _inventoryItems[index] = item;
        OnSlotChanged?.Invoke(index);
    }

    public int SlotCount => _inventoryItems.Count;
    #endregion

    #region 인스펙터

    #endregion

    #region 내부 변수
    private List<ItemInstance> _inventoryItems = new List<ItemInstance>();
    private int _baseInventorySlots;
    private float _baseCarryWeight;
    public event System.Action<int> OnSlotChanged;
    #endregion

    #region 프로퍼티
    public IReadOnlyList<ItemInstance> InventorySlots => _inventoryItems;
    public float MaxCarryWeight => _baseCarryWeight;

    public float CurrentWeight
    {
        get
        {
            float total = 0f;
            for (int i = 0; i < _inventoryItems.Count; i++)
            {
                if (_inventoryItems[i] != null)
                {
                    total += _inventoryItems[i].TotalWeight;
                }
            }
            return total;
        }
    }

    public int UsedSlotCount
    {
        get
        {
            int count = 0;
            for (int i = 0; i < _inventoryItems.Count; i++)
            {
                if (_inventoryItems[i] != null)
                {
                    count++;
                }
            }
            return count;
        }
    }
    #endregion

    #region 외부 호출 함수
    public void Init(int baseInventorySlots, float baseCarryWeight)
    {
        _baseInventorySlots = baseInventorySlots;
        _baseCarryWeight = baseCarryWeight;

        _inventoryItems.Clear();

        for (int i = 0; i < _baseInventorySlots; i++)
        {
            _inventoryItems.Add(null);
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
            _inventoryItems.Add(null);
        }
    }

    public float CalculateCurrentWeight()
    {
        float totalWeight = 0f;

        foreach (ItemInstance item in _inventoryItems)
        {
            if (item == null)
            {
                continue;
            }

            totalWeight += item.TotalWeight;
        }

        return totalWeight;
    }
    #endregion
}
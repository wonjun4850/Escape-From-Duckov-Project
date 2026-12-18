using System;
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

    public bool CanSetItem(int index, ItemInstance item)
    {
        return index >= 0 && index < SlotCount;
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
    public event Action OnSlotCountChanged;
    #endregion

    #region 프로퍼티
    public IReadOnlyList<ItemInstance> InventorySlots => _inventoryItems;
    public float MaxCarryWeight => _baseCarryWeight;
    public int BaseInventorySlots => _baseInventorySlots;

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

    public int CashAmount
    {
        get
        {
            int count = 0;
            for (int i = 0; i < _inventoryItems.Count; i++)
            {
                if (_inventoryItems[i] == null || _inventoryItems[i].ItemData == null)
                {
                    continue;
                }

                if (_inventoryItems[i].ItemData.ItemId == "m_cash")
                {
                    count += _inventoryItems[i].Amount;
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

            foreach (ItemInstance item in _inventoryItems)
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

    public void Arrange()
    {
        int nullCount = 0;

        foreach (ItemInstance item in _inventoryItems)
        {
            if (item == null)
            {
                nullCount++;
            }
        }

        _inventoryItems.RemoveAll(item => item == null);

        for (int i = 0; i < nullCount; i++)
        {
            _inventoryItems.Add(null);
        }

        for (int i = 0; i < _inventoryItems.Count; i++)
        {
            OnSlotChanged?.Invoke(i);
        }
    }

    public bool TryAddItem(ItemInstance item)
    {
        if (item == null)
        {
            return false;
        }

        for (int i = 0; i < _inventoryItems.Count; i++)
        {
            if (_inventoryItems[i] == null)
            {
                continue;
            }

            if (item.ItemData.ItemId != _inventoryItems[i].ItemData.ItemId)
            {
                continue;
            }

            int origin = item.Amount;
            int remain = _inventoryItems[i].AddAmountAndGetRemaining(origin);
            int add = origin - remain;

            if (add > 0)
            {
                item.Consume(add);
                OnSlotChanged?.Invoke(i);
            }

            if (item.IsDepleted())
            {
                return true;
            }
        }

        for (int i = 0; i < _inventoryItems.Count; i++)
        {
            if (_inventoryItems[i] != null)
            {
                continue;
            }

            _inventoryItems[i] = item;
            OnSlotChanged?.Invoke(i);
            return true;
        }

        return false;
    }

    public bool CanReduceSlots(int targetSlotCount)
    {
        if (targetSlotCount < 0 || targetSlotCount > SlotCount)
        {
            return false;
        }

        return UsedSlotCount <= targetSlotCount;
    }

    public bool SetSlotCount(int targetSlotCount)
    {
        if (targetSlotCount == SlotCount)
        {
            return true;
        }

        if (!CanReduceSlots(targetSlotCount) && targetSlotCount < SlotCount)
        {
            return false;
        }

        if (targetSlotCount > SlotCount)
        {
            AddSlots(targetSlotCount - SlotCount);
        }

        else if (targetSlotCount < SlotCount)
        {
            for (int i = targetSlotCount; i < SlotCount; i++)
            {
                if (_inventoryItems[i] != null)
                {
                    int emptyIndex = _inventoryItems.FindIndex(0, targetSlotCount, item => item == null);

                    if (emptyIndex == -1)
                    {
                        return false;
                    }

                    _inventoryItems[emptyIndex] = _inventoryItems[i];
                    _inventoryItems[i] = null;
                }
            }

            _inventoryItems.RemoveRange(targetSlotCount, _inventoryItems.Count - targetSlotCount);
        }

        OnSlotCountChanged?.Invoke();

        for (int i = 0; i < SlotCount; i++)
        {
            OnSlotChanged?.Invoke(i);
        }

        return true;
    }

    public int CountAmmo(AmmoItemDataSO.EAmmoType ammoType)
    {
        if (ammoType == AmmoItemDataSO.EAmmoType.None)
        {
            return 0;
        }

        int total = 0;

        foreach (var item in _inventoryItems)
        {
            if (item == null)
            {
                continue;
            }

            if (item.ItemData is not AmmoItemDataSO ammoItem)
            {
                continue;
            }

            if (ammoItem.AmmoType == ammoType)
            {
                total += item.Amount;
            }
        }

        return total;
    }

    public int RemoveAmmo(AmmoItemDataSO.EAmmoType ammoType, int count)
    {
        if (ammoType == AmmoItemDataSO.EAmmoType.None || count <= 0)
        {
            return 0;
        }

        int remain = count;

        for (int i = 0; i < _inventoryItems.Count; i++)
        {
            if (remain <= 0)
            {
                break;
            }

            ItemInstance item = _inventoryItems[i];

            if (item == null)
            {
                continue;
            }

            if (item.ItemData is not AmmoItemDataSO ammoItem || ammoItem.AmmoType != ammoType)
            {
                continue;
            }

            int take = Mathf.Min(remain, item.Amount);

            if (!item.Consume(take))
            {
                continue;
            }

            remain -= take;

            if (item.IsDepleted())
            {
                SetItem(i, null);
            }

            else
            {
                SetItem(i, item);
            }
        }

        return count - remain;
    }
    #endregion
}
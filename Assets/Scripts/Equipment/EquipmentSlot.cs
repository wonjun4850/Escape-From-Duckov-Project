using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EquipmentSlot : MonoBehaviour, ISlotCollection
{
    #region 인터페이스 구현
    public int SlotCount => _equipmentSlots.Length;

    public ItemInstance GetItem(int index)
    {
        if (index < 0 || index >= _equipmentSlots.Length)
        {
            return null;
        }

        return _equipmentSlots[index];
    }

    public void SetItem(int index, ItemInstance item)
    {
        if (index < 0 || index >= _equipmentSlots.Length)
        {
            return;
        }

        if (!CanEquip(index, item))
        {
            return;
        }

        _equipmentSlots[index] = item;
        OnSlotChanged?.Invoke(index);
    }

    public bool CanSetItem(int index, ItemInstance item)
    {
        if (!CanEquip(index, item))
        {
            return false;
        }

        return _equipmenthandler == null || _equipmenthandler.CanChangeEquipment(index, item);
    }
    #endregion

    public enum EEquipmentSlotIndex
    {
        Weapon1 = 0,
        Weapon2 = 1,
        Head = 2,
        Body = 3,
        Backpack = 4,
        Totem1 = 5,
        Totem2 = 6
    }

    #region 인스펙터

    #endregion

    #region 내부 변수
    private ItemInstance[] _equipmentSlots = new ItemInstance[7];
    public event System.Action<int> OnSlotChanged;
    private EquipmentHandler _equipmenthandler;
    #endregion

    #region 프로퍼티
    public IReadOnlyList<ItemInstance> EquipmentSlots => _equipmentSlots;

    public float CurrentWeight
    {
        get
        {
            float total = 0f;

            for (int i = 0; i < _equipmentSlots.Length; i++)
            {
                if (_equipmentSlots[i] != null)
                {
                    total += _equipmentSlots[i].TotalWeight;
                }
            }

            return total;
        }
    }
    #endregion

    private void Awake()
    {
        _equipmenthandler = GetComponent<EquipmentHandler>();
    }

    #region 외부 호출 함수
    public bool CanEquip(int index, ItemInstance item)
    {
        if (index < 0 || index >= _equipmentSlots.Length)
        {
            return false;
        }

        if (item == null)
        {
            return true;
        }

        if (item.ItemData is not EquipmentItemDataSO equipment)
        {
            return false;
        }

        switch ((EEquipmentSlotIndex)index)
        {
            case EEquipmentSlotIndex.Weapon1:
            case EEquipmentSlotIndex.Weapon2:
                return equipment.EquipmentSlot == EquipmentItemDataSO.EEquipmentSlot.Weapon;


            case EEquipmentSlotIndex.Head:
                return equipment.EquipmentSlot == EquipmentItemDataSO.EEquipmentSlot.Head;


            case EEquipmentSlotIndex.Body:
                return equipment.EquipmentSlot == EquipmentItemDataSO.EEquipmentSlot.Body;


            case EEquipmentSlotIndex.Backpack:
                return equipment.EquipmentSlot == EquipmentItemDataSO.EEquipmentSlot.Backpack;


            case EEquipmentSlotIndex.Totem1:
            case EEquipmentSlotIndex.Totem2:
                return equipment.EquipmentSlot == EquipmentItemDataSO.EEquipmentSlot.Totem;

            default:
                return false;
        }
    }

    public bool CanUnequip(int index, ISlotCollection target)
    {
        return _equipmenthandler == null || _equipmenthandler.CanChangeEquipment(index, null, target);
    }

    public bool HasWeaponInSlot(int weaponIndex)
    {
        int slotIndex = (int)EEquipmentSlotIndex.Weapon1 + weaponIndex;

        if (weaponIndex < 0 || slotIndex > (int)EEquipmentSlotIndex.Weapon2)
        {
            return false;
        }

        return _equipmentSlots[slotIndex] != null;
    }
    #endregion
}
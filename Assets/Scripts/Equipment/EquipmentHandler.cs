using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static TotemItemDataSO;

public class EquipmentHandler : MonoBehaviour
{
    #region 인스펙터

    #endregion

    #region 내부 변수
    private Inventory _inventory;
    private EquipmentSlot _equipmentSlot;
    private HpSystem _hpSystem;
    #endregion

    #region 프로퍼티
    public float BonusCarryWeight { get; private set; }
    public int BonusInventorySlots { get; private set; }
    #endregion

    private void Awake()
    {
        _inventory = GetComponent<Inventory>();
        _equipmentSlot = GetComponent<EquipmentSlot>();
        _hpSystem = GetComponent<HpSystem>();
    }

    private void OnEnable()
    {
        if (_equipmentSlot != null)
        {
            _equipmentSlot.OnSlotChanged += OnEquipmentChanged;
        }
    }

    private void OnDisable()
    {
        if (_equipmentSlot != null)
        {
            _equipmentSlot.OnSlotChanged -= OnEquipmentChanged;
        }
    }

    private void OnEquipmentChanged(int index)
    {
        CalculateEquipmentStats();
        _inventory.SetSlotCount(_inventory.BaseInventorySlots + BonusInventorySlots);
    }

    private int FindEmptySlot(ItemInstance item)
    {
        if (item.ItemData is not EquipmentItemDataSO equipment)
        {
            return -1;
        }

        switch (equipment.EquipmentSlot)
        {
            case EquipmentItemDataSO.EEquipmentSlot.Weapon:
                return GetEmptySlotIndex(item, (int)EquipmentSlot.EEquipmentSlotIndex.Weapon1, 2);

            case EquipmentItemDataSO.EEquipmentSlot.Head:
                return GetEmptySlotIndex(item, (int)EquipmentSlot.EEquipmentSlotIndex.Head, 1);

            case EquipmentItemDataSO.EEquipmentSlot.Body:
                return GetEmptySlotIndex(item, (int)EquipmentSlot.EEquipmentSlotIndex.Body, 1);

            case EquipmentItemDataSO.EEquipmentSlot.Backpack:
                return GetEmptySlotIndex(item, (int)EquipmentSlot.EEquipmentSlotIndex.Backpack, 1);

            case EquipmentItemDataSO.EEquipmentSlot.Totem:
                return GetEmptySlotIndex(item, (int)EquipmentSlot.EEquipmentSlotIndex.Totem1, 2);

            default:
                return -1;
        }
    }

    private int GetEmptySlotIndex(ItemInstance item, int startIndex, int count)
    {
        for (int i = startIndex; i < startIndex + count; i++)
        {
            if (_equipmentSlot.CanEquip(i, item) && _equipmentSlot.GetItem(i) == null)
            {
                return i;
            }
        }

        return -1;
    }

    private int GetFirstSlotIndex(EquipmentItemDataSO equipment)
    {
        switch (equipment.EquipmentSlot)
        {
            case EquipmentItemDataSO.EEquipmentSlot.Weapon:
                return (int)EquipmentSlot.EEquipmentSlotIndex.Weapon1;

            case EquipmentItemDataSO.EEquipmentSlot.Head:
                return (int)EquipmentSlot.EEquipmentSlotIndex.Head;

            case EquipmentItemDataSO.EEquipmentSlot.Body:
                return (int)EquipmentSlot.EEquipmentSlotIndex.Body;

            case EquipmentItemDataSO.EEquipmentSlot.Backpack:
                return (int)EquipmentSlot.EEquipmentSlotIndex.Backpack;

            case EquipmentItemDataSO.EEquipmentSlot.Totem:
                return (int)EquipmentSlot.EEquipmentSlotIndex.Totem1;

            default:
                return -1;
        }
    }

    private void CalculateEquipmentStats()
    {
        float bonusDefense = 0f;
        float bonusMaxHealth = 0f;
        float bonusCarryWeight = 0f;
        int bonusInventorySlots = 0;

        for (int i = 0; i < _equipmentSlot.SlotCount; i++)
        {
            ItemInstance item = _equipmentSlot.GetItem(i);

            if (item == null)
            {
                continue;
            }

            if (item.ItemData is ArmorItemDataSO armor)
            {
                bonusDefense += armor.ArmorValue;
                bonusCarryWeight += armor.ExtraCarryWeight;
            }

            else if (item.ItemData is TotemItemDataSO totem)
            {
                switch (totem.TotemType)
                {
                    case ETotemType.Defense:
                        bonusDefense += totem.BonusValue;
                        break;

                    case ETotemType.Health:
                        bonusMaxHealth += totem.BonusValue;
                        break;

                    case ETotemType.CarryWeight:
                        bonusCarryWeight += totem.BonusValue;
                        break;
                }
            }

            bonusInventorySlots += GetExtraInventorySlots(item);
        }

        _hpSystem.SetBonusMaxHealth(bonusMaxHealth);
        _hpSystem.SetDefense(bonusDefense);
        BonusCarryWeight = bonusCarryWeight;
        BonusInventorySlots = bonusInventorySlots;
    }

    #region 외부 호출 함수
    public bool TryEquip(ISlotCollection source, int sourceIndex)
    {
        if (source == null)
        {
            return false;
        }

        ItemInstance item = source.GetItem(sourceIndex);

        if (item == null)
        {
            return false;
        }

        if (item.ItemData is not EquipmentItemDataSO equipment)
        {
            return false;
        }

        int targetIndex = FindEmptySlot(item);

        if (targetIndex == -1)
        {
            targetIndex = GetFirstSlotIndex(equipment);
        }

        if (!_equipmentSlot.CanEquip(targetIndex, item))
        {
            return false;
        }

        if (ItemTransferHandler.Instance == null)
        {
            return false;
        }

        return ItemTransferHandler.Instance.MoveItem(source, sourceIndex, _equipmentSlot, targetIndex);
    }

    public bool TryUnequip(int equipmentIndex)
    {
        if (equipmentIndex < 0 || equipmentIndex >= _equipmentSlot.SlotCount)
        {
            return false;
        }

        ItemInstance item = _equipmentSlot.GetItem(equipmentIndex);

        if (item == null)
        {
            return false;
        }

        if (ItemTransferHandler.Instance == null)
        {
            return false;
        }

        return ItemTransferHandler.Instance.AutoMoveItem(_equipmentSlot, equipmentIndex, _inventory);
    }

    public bool IsEquippedSlot(ISlotCollection slotCollection)
    {
        return ReferenceEquals(slotCollection, _equipmentSlot);
    }

    public bool CanChangeEquipment(int index, ItemInstance Item, ISlotCollection target = null)
    {
        int remove = GetExtraInventorySlots(_equipmentSlot.GetItem(index));
        int add = GetExtraInventorySlots(Item);
        int total = _inventory.SlotCount - remove + add;

        if (total >= _inventory.SlotCount)
        {
            return true;
        }

        int usedSlots = _inventory.UsedSlotCount;

        if (Item == null && ReferenceEquals(target, _inventory))
        {
            usedSlots++;
        }

        return usedSlots <= total;
    }

    private int GetExtraInventorySlots(ItemInstance item)
    {
        if (item == null)
        {
            return 0;
        }

        if (item.ItemData is ArmorItemDataSO armor)
        {
            return armor.ExtraInventorySlots;
        }

        if (item.ItemData is TotemItemDataSO totem && totem.TotemType == ETotemType.InventorySlot)
        {
            return Mathf.RoundToInt(totem.BonusValue);
        }

        return 0;
    }
    #endregion
}

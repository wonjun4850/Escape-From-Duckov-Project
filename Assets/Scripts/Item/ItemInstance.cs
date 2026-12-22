using System;
using UnityEngine;

[System.Serializable]
public class ItemInstance
{
    private BaseItemDataSO itemData;
    private int amount;
    private float remainingUse;
    private bool isSearched;
    private int currentAmmo;

    public BaseItemDataSO ItemData => itemData;
    public int Amount => amount;
    public float RemainingUse => remainingUse;
    public bool IsSearched => isSearched;
    public float TotalWeight => itemData != null ? itemData.ItemWeight * amount : 0f;
    public int TotalPrice => itemData != null ? itemData.ItemPrice * amount : 0;
    public int CurrentAmmo => currentAmmo;

    public ItemInstance(BaseItemDataSO itemData, int amount, float remainingUse, bool isSearched = true, int currentAmmo = 0)
    {
        this.itemData = itemData;
        this.amount = amount;
        this.remainingUse = remainingUse;
        this.isSearched = isSearched;
        this.currentAmmo = currentAmmo;
    }

    #region 외부 호출 함수
    public bool Consume(int count)
    {
        if (count <= 0)
        {
            return false;
        }

        if (itemData is ConsumableItemDataSO consumableItem && consumableItem.ReusableCount > 0)
        {
            if (remainingUse < count)
            {
                return false;
            }

            remainingUse -= count;
        }

        else
        {
            if (amount < count)
            {
                return false;
            }

            amount -= count;
        }

        return true;
    }

    public bool IsDepleted()
    {
        if (itemData is ConsumableItemDataSO consumableItem && consumableItem.ReusableCount > 0)
        {
            return remainingUse <= 0;
        }

        return amount <= 0;
    }

    public int AddAmountAndGetRemaining(int count)
    {
        if (count <= 0)
        {
            return count;
        }

        int extraSpace = itemData.MaxStackSize - amount;

        if (extraSpace <= 0)
        {
            return count;
        }

        int add = Mathf.Min(count, extraSpace);

        amount += add;

        return count - add;
    }

    public void SetSearched(bool value)
    {
        isSearched = value;
    }

    public bool CanUse(HpSystem hpsystem)
    {
        if (!(itemData is ConsumableItemDataSO consumable))
        {
            return false;
        }

        if (consumable.ReusableCount > 0)
        {
            if (remainingUse <= 0)
            {
                return false;
            }
        }

        else
        {
            if (amount <= 0)
            {
                return false;
            }
        }

        bool canRestore = false;

        if (consumable.HealthRestore > 0)
        {
            if (hpsystem.GetCurrentHp() < hpsystem.GetMaxHp())
            {
                canRestore = true;
            }
        }

        if (consumable.EnergyRestore > 0)
        {
            canRestore = true;
        }

        if (consumable.HydrationRestore > 0)
        {
            canRestore = true;
        }

        return canRestore;
    }

    public bool CompleteUse(HpSystem hpsystem, SurvivalSystem survivalSystem)
    {
        if (!(itemData is ConsumableItemDataSO consumable))
        {
            return false;
        }

        if (!Consume(1))
        {
            return false;
        }

        if (consumable.HealthRestore > 0)
        {
            hpsystem.Heal(consumable.HealthRestore);
        }

        if (consumable.EnergyRestore > 0)
        {
            survivalSystem.RestoreEnergy(consumable.EnergyRestore);
        }

        if (consumable.HydrationRestore > 0)
        {
            survivalSystem.RestoreHydration(consumable.HydrationRestore);
        }

        return true;
    }

    public bool ConsumeAmmo(int count = 1)
    {
        if (itemData is not WeaponItemDataSO)
        {
            return false;
        }

        if (count <= 0 || currentAmmo < count)
        {
            return false;
        }

        currentAmmo -= count;
        return true;
    }

    public void ReloadAmmo(int amount)
    {
        if (itemData is not WeaponItemDataSO weaponData)
        {
            return;
        }

        currentAmmo = Mathf.Clamp(currentAmmo + amount, 0, weaponData.MagazineSize);
    }
    #endregion
}
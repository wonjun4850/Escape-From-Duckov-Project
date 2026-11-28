using System.Collections.Generic;
using UnityEngine;

public static class LootGenerator
{
    public static bool TryGenerateRandomLoot(LootTableSO lootTable, out ItemInstance itemInstance)
    {
        itemInstance = null;

        if (lootTable == null)
        {
            return false;
        }

        var lootItems = lootTable.RandomLootItems;

        float totalWeight = 0f;

        foreach (var lootItem in lootItems)
        {
            if (lootItem.itemData == null || lootItem.weight <= 0f)
            {
                continue;
            }

            if (lootItem.minAmount < 1 || lootItem.maxAmount < 1)
            {
                continue;
            }

            totalWeight += lootItem.weight;
        }

        if (totalWeight <= 0f)
        {
            return false;
        }

        float randomValue = Random.Range(0f, totalWeight);

        foreach (var lootItem in lootItems)
        {
            if (lootItem.itemData == null || lootItem.weight <= 0f)
            {
                continue;
            }

            if (lootItem.minAmount < 1 || lootItem.maxAmount < 1)
            {
                continue;
            }

            randomValue -= lootItem.weight;

            if (randomValue < 0f)
            {
                int min = Mathf.Min(lootItem.minAmount, lootItem.maxAmount);
                int max = Mathf.Max(lootItem.minAmount, lootItem.maxAmount);

                float remainingUse = 0f;

                if (lootItem.itemData is ConsumableItemDataSO consumable)
                {
                    remainingUse = consumable.ReusableCount;
                }

                int amount = Random.Range(min, max + 1);

                itemInstance = new ItemInstance(lootItem.itemData, amount, remainingUse, false);

                return true;
            }
        }

        return false;
    }

    public static bool TryGenerateFixedLoot(LootTableSO lootTable, out List<ItemInstance> itemInstances)
    {
        itemInstances = new List<ItemInstance>();

        if (lootTable == null)
        {
            return false;
        }

        var lootItems = lootTable.FixedLootItems;

        foreach (var lootItem in lootItems)
        {
            if (lootItem.itemData == null)
            {
                continue;
            }

            if (lootItem.minAmount < 1 || lootItem.maxAmount < 1)
            {
                continue;
            }

            int min = Mathf.Min(lootItem.maxAmount, lootItem.minAmount);
            int max = Mathf.Max(lootItem.maxAmount, lootItem.minAmount);

            int randomAmount = Random.Range(min, max + 1);

            float remainingUse = 0f;

            if (lootItem.itemData is ConsumableItemDataSO consumable)
            {
                remainingUse = consumable.ReusableCount;
            }

            itemInstances.Add(new ItemInstance(lootItem.itemData, randomAmount, remainingUse, false));
        }

        return itemInstances.Count > 0;
    }
}
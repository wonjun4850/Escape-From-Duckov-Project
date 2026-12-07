using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemUseHandler : MonoBehaviour
{
    #region 인스펙터

    #endregion

    #region 내부 변수
    private HpSystem _hpSystem;
    private SurvivalSystem _survivalSystem;
    #endregion

    private void Awake()
    {
        _hpSystem = GetComponent<HpSystem>();
        _survivalSystem = GetComponent<SurvivalSystem>();
    }

    #region 외부 호출 함수
    public bool TryUse(ISlotCollection slot, int index)
    {
        if (slot == null || slot.SlotCount <= index || index < 0)
        {
            return false;
        }

        ItemInstance item = slot.GetItem(index);

        if (item == null)
        {
            return false;
        }

        if (!item.CanUse(_hpSystem))
        {
            return false;
        }

        return true;
    }

    public bool CompleteUse(ISlotCollection slot, int index)
    {
        if (slot == null || slot.SlotCount <= index || index < 0)
        {
            return false;
        }

        ItemInstance item = slot.GetItem(index);

        if (item == null)
        {
            return false;
        }

        if (!item.CompleteUse(_hpSystem, _survivalSystem))
        {
            return false;
        }

        if (item.IsDepleted())
        {
            slot.SetItem(index, null);
            return true;
        }

        slot.SetItem(index, item);
        return true;
    }
    #endregion
}
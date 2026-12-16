using UnityEngine;

public class UI_Equipment : MonoBehaviour
{
    #region 인스펙터
    [Header("장비 슬롯")]
    [SerializeField] private UI_EquipmentSlot[] _slots = new UI_EquipmentSlot[7];
    #endregion

    #region 내부 변수
    private EquipmentSlot _equipmentSlot;
    private EquipmentHandler _equipmentHandler;
    #endregion

    private void OnDestroy()
    {
        UnsubscribeEquipment();
    }

    private void SlotChanged(int index)
    {
        if (index < 0 || index >= _slots.Length)
        {
            return;
        }

        RefreshSlot(index);
    }

    private void RefreshSlot(int index)
    {
        ItemInstance item = _equipmentSlot.GetItem(index);

        _slots[index].ClearSlot();

        if (item != null)
        {
            _slots[index].SetSlot(item);
        }
    }

    private void UnsubscribeEquipment()
    {
        if (_equipmentSlot != null)
        {
            _equipmentSlot.OnSlotChanged -= SlotChanged;
            _equipmentSlot = null;
        }
    }

    private void UpdateSlots(EquipmentSlot equipmentSlot, EquipmentHandler equipmentHandler)
    {
        for (int i = 0; i < _slots.Length; i++)
        {
            if (_slots[i] == null)
            {
                Debug.LogError($"UI_Equipment 슬롯 {i + 1}번 null");
                continue;
            }

            _slots[i].SetSlotCollection(equipmentSlot);
            _slots[i].SetIndex(i);
            _slots[i].SetEquipmentHandler(equipmentHandler);
            RefreshSlot(i);
        }
    }

    #region 외부 호출 함수
    public void Setup(EquipmentSlot equipmentSlot, EquipmentHandler equipmentHandler)
    {
        UnsubscribeEquipment();

        _equipmentSlot = equipmentSlot;
        _equipmentHandler = equipmentHandler;

        if (_equipmentSlot == null)
        {
            Debug.LogError("_equipmentSlot = null");
            return;
        }

        if (_equipmentHandler == null)
        {
            Debug.LogError("_equipmentHandler = null");
            return;
        }

        UpdateSlots(_equipmentSlot, _equipmentHandler);

        _equipmentSlot.OnSlotChanged += SlotChanged;
    }
    #endregion
}
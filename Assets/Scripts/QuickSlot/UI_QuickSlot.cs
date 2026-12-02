using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_QuickSlot : MonoBehaviour
{
    #region 인스펙터
    [Header("매니저 참조")]
    [SerializeField] private QuickSlotManager _quickSlotManager;

    [Header("슬롯 오브젝트 참조")]
    [SerializeField] private UI_QuickSlotSlot[] _slots;
    #endregion

    #region 내부 변수
    private Coroutine _bindCoroutine;
    #endregion

    private void Awake()
    {
        if (_quickSlotManager == null)
        {
            Debug.LogError("UI_QuickSlot 매니저 참조 Null");
        }

        for (int i = 0; i < _slots.Length; i++)
        {
            if (_slots[i] == null)
            {
                Debug.LogError($"UI_QuickSlot: {i}번 슬롯 참조 Null");
            }
        }

        if (_slots.Length != 6)
        {
            Debug.LogError("UI_QuickSlot 슬롯 참조 개수 확인");
        }
    }
    private void OnEnable()
    {
        _bindCoroutine = StartCoroutine(CO_Bind());
    }

    private void OnDisable()
    {
        if (_bindCoroutine != null)
        {
            StopCoroutine(_bindCoroutine);
            _bindCoroutine = null;
        }

        if (_quickSlotManager != null)
        {
            _quickSlotManager.OnQuickSlotChanged -= QuickSlotChanged;
        }
    }

    private IEnumerator CO_Bind()
    {
        yield return new WaitUntil(() => _quickSlotManager != null && _quickSlotManager.IsInit);

        _quickSlotManager.OnQuickSlotChanged += QuickSlotChanged;

        Refresh();

        _bindCoroutine = null;
    }

    private void QuickSlotChanged(int quickSlotIndex)
    {
        if (quickSlotIndex < 0 || quickSlotIndex >= _slots.Length)
        {
            return;
        }

        _slots[quickSlotIndex].ClearSlot();

        ItemInstance item = _quickSlotManager.QuickSlots[quickSlotIndex].ItemInstance;

        if (item != null)
        {
            _slots[quickSlotIndex].SetSlot(item);
        }
    }

    private void Refresh()
    {
        for (int i = 0; i < _slots.Length; i++)
        {
            QuickSlotChanged(i);
        }
    }
}
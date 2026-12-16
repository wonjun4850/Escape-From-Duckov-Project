using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_QuickSlot : MonoBehaviour
{
    #region 인스펙터
    [Header("매니저 참조")]
    [SerializeField] private QuickSlotManager _quickSlotManager;

    [Header("무기슬롯 오브젝트 참조")]
    [SerializeField] private UI_QuickSlotSlot[] _weaponSlots;

    [Header("퀵슬롯 오브젝트 참조")]
    [SerializeField] private UI_QuickSlotSlot[] _quickSlots;

    [Header("HUD 에서만 체크")]
    [SerializeField] private bool _isHud = false;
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

        if (_isHud && _weaponSlots.Length != QuickSlotManager.WEAPON_SLOT_COUNT)
        {
            Debug.LogError("슬롯 확인필요");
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

            if (_isHud)
            {
                _quickSlotManager.OnHighlightSlotChanged -= HighlightSlotChanged;
            }
        }
    }

    private IEnumerator CO_Bind()
    {
        yield return new WaitUntil(() => _quickSlotManager != null && _quickSlotManager.IsInit);

        _quickSlotManager.OnQuickSlotChanged += QuickSlotChanged;

        if (_isHud)
        {
            _quickSlotManager.OnHighlightSlotChanged += HighlightSlotChanged;
            HighlightSlotChanged();
        }

        Refresh();

        _bindCoroutine = null;
    }

    private void QuickSlotChanged(int quickSlotIndex)
    {
        if (quickSlotIndex < 0 || quickSlotIndex >= _quickSlots.Length)
        {
            return;
        }

        _quickSlots[quickSlotIndex].ClearSlot();

        ItemInstance item = _quickSlotManager.QuickSlots[quickSlotIndex].ItemInstance;

        if (item != null)
        {
            _quickSlots[quickSlotIndex].SetSlot(item);
        }
    }

    private void Refresh()
    {
        for (int i = 0; i < _quickSlots.Length; i++)
        {
            QuickSlotChanged(i);
        }
    }

    private void HighlightSlotChanged()
    {
        int highlightIndex = _quickSlotManager.HighlightIndex;

        for (int i = 0; i < _weaponSlots.Length; i++)
        {
            _weaponSlots[i].SetSelectBorder(i == highlightIndex);
        }

        for (int i = 0; i < _quickSlots.Length; i++)
        {
            _quickSlots[i].SetSelectBorder(i + QuickSlotManager.WEAPON_SLOT_COUNT == highlightIndex);
        }
    }
}
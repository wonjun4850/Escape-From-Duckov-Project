using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UI_QuickSlotSlot : UI_SlotBase
{
    #region 인스펙터
    [Header("HUD 전용")]
    [SerializeField] private Image _outline;
    [SerializeField] private Image _blur;

    [Header("탄약 갱신")]
    [SerializeField] private GameObject _ammoParentsObj;
    [SerializeField] private TextMeshProUGUI _currentAmmoText;
    [SerializeField] private TextMeshProUGUI _inventoryAmmoText;
    #endregion

    protected override void Awake()
    {
        base.Awake();

        if (_outline != null)
        {
            _outline.color = new Color32(0, 0, 0, 150);
        }

        if (_blur != null)
        {
            _blur.color = new Color32(0, 0, 0, 150);
        }
    }

    #region 외부 호출 함수
    public override void SetSlot(ItemInstance itemInstance)
    {
        if (_outline != null)
        {
            _outline.color = new Color32(225, 225, 225, 255);
        }

        if (_blur != null)
        {
            _blur.color = new Color32(225, 225, 225, 255);
        }

        base.SetSlot(itemInstance);
    }

    public void ClearSlot()
    {
        if (_outline != null)
        {
            _outline.color = new Color32(0, 0, 0, 150);
        }

        if (_blur != null)
        {
            _blur.color = new Color32(0, 0, 0, 150);
        }

        ClearBaseSlot();
    }

    public void SetAmmoText(int currentAmmo, int inventoryAmmo)
    {
        if (_currentAmmoText != null)
        {
            _currentAmmoText.text = currentAmmo.ToString();
        }

        if (_inventoryAmmoText != null)
        {
            _inventoryAmmoText.text = inventoryAmmo.ToString();
        }
    }

    public void ClearAmmoText()
    {
        if (_currentAmmoText != null)
        {
            _currentAmmoText.text = string.Empty;
        }

        if (_inventoryAmmoText != null)
        {
            _inventoryAmmoText.text = string.Empty;
        }
    }

    public void SetAmmoTextActive(bool isActive)
    {
        if (_ammoParentsObj == null)
        {
            return;
        }

        _ammoParentsObj.SetActive(isActive);
    }
    #endregion

    #region UI 이벤트 함수
    public override void OnDrop(PointerEventData eventData)
    {
        // 드래그 드롭을 통한 퀵슬롯 등록 방지
    }
    #endregion
}
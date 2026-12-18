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
    private int _beforeHighlightIndex = -1;
    private WeaponAmmo _currentAmmo;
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

        _quickSlotManager.OnQuickSlotChanged -= QuickSlotChanged;

        if (_isHud)
        {
            _quickSlotManager.OnHoldWeaponChanged -= HoldWeaponChanged;
            _quickSlotManager.OnHighlightSlotChanged -= HighlightSlotChanged;

            if (_quickSlotManager.Player != null)
            {
                _quickSlotManager.Player.EquipmentSlot.OnSlotChanged -= WeaponSlotChanged;
                _quickSlotManager.Player.Inventory.OnSlotChanged -= InventorySlotChanged;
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
            _quickSlotManager.OnHoldWeaponChanged += HoldWeaponChanged;

            if (_quickSlotManager.Player != null)
            {
                _quickSlotManager.Player.EquipmentSlot.OnSlotChanged += WeaponSlotChanged;
                _quickSlotManager.Player.Inventory.OnSlotChanged += InventorySlotChanged;
            }

            HighlightSlotChanged();
            HoldWeaponChanged(_quickSlotManager.HoldWeaponIndex);
        }

        RefreshQuickSlot();
        RefreshWeaponSlot();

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

    private void HighlightSlotChanged()
    {
        int highlightIndex = _quickSlotManager.HighlightIndex;

        for (int i = 0; i < _weaponSlots.Length; i++)
        {
            _weaponSlots[i].SetSelectBorder(i == highlightIndex);
            _weaponSlots[i].SetAmmoTextActive(i == highlightIndex);

            if (i == highlightIndex && _beforeHighlightIndex != highlightIndex)
            {
                _weaponSlots[i].PlayPunchAnim();
            }
        }

        for (int i = 0; i < _quickSlots.Length; i++)
        {
            _quickSlots[i].SetSelectBorder(i + QuickSlotManager.WEAPON_SLOT_COUNT == highlightIndex);
        }

        _beforeHighlightIndex = highlightIndex;
    }

    private void WeaponSlotChanged(int weaponSlotIndex)
    {
        if (weaponSlotIndex < 0 || weaponSlotIndex >= _weaponSlots.Length)
        {
            return;
        }

        _weaponSlots[weaponSlotIndex].ClearSlot();

        ItemInstance item = _quickSlotManager.Player.EquipmentSlot.GetItem(weaponSlotIndex);

        if (item != null)
        {
            _weaponSlots[weaponSlotIndex].SetSlot(item);
        }
    }

    private void RefreshQuickSlot()
    {
        for (int i = 0; i < _quickSlots.Length; i++)
        {
            QuickSlotChanged(i);
        }
    }

    private void RefreshWeaponSlot()
    {
        if (!_isHud)
        {
            return;
        }

        for (int i = 0; i < _weaponSlots.Length; i++)
        {
            WeaponSlotChanged(i);
        }
    }

    private void HoldWeaponChanged(int weaponIndex)
    {
        if (_currentAmmo != null)
        {
            _currentAmmo.OnAmmoChanged -= AmmoChanged;
            _currentAmmo = null;
        }

        if (weaponIndex < 0)
        {
            ClearAmmo();
            return;
        }

        Weapon weapon = _quickSlotManager.Player.PlayerCombat.CurrentWeapon;

        if (weapon == null || weapon.Ammo == null)
        {
            ClearAmmo();
            return;
        }

        _currentAmmo = weapon.Ammo;
        _currentAmmo.OnAmmoChanged += AmmoChanged;

        AmmoChanged();
    }

    private void AmmoChanged()
    {
        if (_currentAmmo == null)
        {
            ClearAmmo();
            return;
        }

        int weaponIndex = _quickSlotManager.HoldWeaponIndex;

        if (weaponIndex < 0 || weaponIndex >= _weaponSlots.Length)
        {
            ClearAmmo();
            return;
        }

        Weapon weapon = _quickSlotManager.Player.PlayerCombat.CurrentWeapon;

        if (weapon == null)
        {
            ClearAmmo();
            return;
        }

        int currentAmmo = _currentAmmo.CurrentAmmo;

        int inventoryAmmo = _quickSlotManager.Player.Inventory.CountAmmo(
            weapon.WeaponData.AmmoType
        );

        _weaponSlots[weaponIndex].SetAmmoText(currentAmmo, inventoryAmmo);
    }

    private void ClearAmmo()
    {
        for (int i = 0; i < _weaponSlots.Length; i++)
        {
            _weaponSlots[i].ClearAmmoText();
        }
    }

    private void InventorySlotChanged(int index)
    {
        if (_currentAmmo != null)
        {
            AmmoChanged();
        }
    }
}
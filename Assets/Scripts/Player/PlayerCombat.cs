using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    #region 인스펙터
    [Header("무기 생성 위치")]
    [SerializeField] private Transform _weaponLoot;
    #endregion

    #region 내부 변수
    private Player _player;
    private IngameCamera _camera;
    private bool _isAiming = false;
    private bool _isFiring = false;
    private ItemInstance _currentWeaponItem;
    private GameObject _currentWeaponObject;
    private Weapon _currentWeapon;
    private Weapon _reloadingWeapon;
    #endregion

    #region 프로퍼티
    public Weapon CurrentWeapon => _currentWeapon;
    #endregion

    private void Awake()
    {
        _player = GetComponent<Player>();
    }

    private void Start()
    {
        InputCommandHub.Instance.RegisterValueCommands<bool>("Player.Fire", new ValueCommand<bool>(OnFire));
        InputCommandHub.Instance.RegisterValueCommands<bool>("Player.Aim", new ValueCommand<bool>(OnAim));
        InputCommandHub.Instance.RegisterCommands("Player.Reload", new SimpleCommand(OnReload));

        if (Camera.main != null)
        {
            _camera = Camera.main.GetComponent<IngameCamera>();
        }

        if (QuickSlotManager.Instance != null)
        {
            QuickSlotManager.Instance.OnHoldWeaponChanged += HoldWeaponChanged;
            HoldWeaponChanged(QuickSlotManager.Instance.HoldWeaponIndex);
        }

        if (_player.PlayerTimeAction != null)
        {
            _player.PlayerTimeAction.OnActionEnded += ReloadEnded;
        }

        if (_player.Movement != null)
        {
            _player.Movement.OnRunStarted += StopAiming;
        }
    }    

    private void OnDestroy()
    {
        if (QuickSlotManager.Instance != null)
        {
            QuickSlotManager.Instance.OnHoldWeaponChanged -= HoldWeaponChanged;
        }

        if (_player.PlayerTimeAction != null)
        {
            _player.PlayerTimeAction.OnActionEnded -= ReloadEnded;
        }

        if (_player.Movement != null)
        {
            _player.Movement.OnRunStarted -= StopAiming;
        }
    }

    void Update()
    {
        if (!_isFiring || _currentWeapon == null)
        {
            return;
        }

        if (_player == null)
        {
            return;
        }

        if (_player.Movement.IsDodging || _player.Movement.IsRunning)
        {
            return;
        }

        bool isHeadShot;
        Vector3 targetPos = GetMouseWorldPosition(out isHeadShot);

        if (_currentWeapon.WeaponData.IsAutomatic)
        {
            _currentWeapon.TryFire(targetPos, isHeadShot);
        }

        else
        {
            _isFiring = false;
            _currentWeapon.TryFire(targetPos, isHeadShot);
        }
    }

    private void HoldWeaponChanged(int weaponIndex)
    {
        ClearCurrentWeapon();

        if (weaponIndex < 0)
        {
            return;
        }

        ItemInstance item = _player.EquipmentSlot.GetItem(weaponIndex);

        if (item == null || item.ItemData is not WeaponItemDataSO || item.ItemData.ItemPrefab == null)
        {
            return;
        }

        GameObject weaponObject = Instantiate(item.ItemData.ItemPrefab, _weaponLoot);
        Weapon weapon = weaponObject.GetComponent<Weapon>();

        if (weapon == null)
        {
            Destroy(weaponObject);
            return;
        }

        _currentWeaponItem = item;
        _currentWeaponObject = weaponObject;
        _currentWeapon = weapon;
        _currentWeapon.Init(_currentWeaponItem, true);

        if (CursorManager.Instance != null)
        {
            CursorManager.Instance.SetActiveWeaponToCrosshair(_currentWeapon);
        }
    }

    private void ClearCurrentWeapon()
    {
        StopAiming();

        _isFiring = false;

        if (_currentWeaponObject != null)
        {
            _currentWeaponObject.SetActive(false);
            Destroy(_currentWeaponObject);
        }

        _currentWeaponItem = null;
        _currentWeaponObject = null;
        _currentWeapon = null;

        if (CursorManager.Instance != null)
        {
            CursorManager.Instance.SetActiveWeaponToCrosshair(null);
        }
    }

    private void OnFire(bool isPress)
    {
        if (_currentWeapon == null)
        {
            return;
        }

        _isFiring = isPress;
    }

    private void OnAim(bool isPress)
    {
        if (_currentWeapon == null)
        {
            return;
        }

        if (isPress && (_player.Movement.IsRunning || _player.Movement.IsDodging))
        {
            return;
        }

        _isAiming = isPress;

        _currentWeapon.SetAimState(_isAiming);

        if (_camera != null)
        {
            _camera.SetAimToFOV(_isAiming);
        }

        if (CursorManager.Instance != null)
        {
            CursorManager.Instance.SetAimStateToCrosshair(_isAiming);
        }
    }

    private Vector3 GetMouseWorldPosition(out bool isHeadShot)
    {
        isHeadShot = false;
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit hit, 100f))
        {
            if (hit.collider.CompareTag("EnemyHead"))
            {
                isHeadShot = true;
            }

            return hit.point;
        }

        return transform.position + transform.forward * 10f;
    }

    private void OnReload()
    {
        if (_currentWeapon == null)
        {
            return;
        }

        WeaponAmmo ammo = _currentWeapon.Ammo;
        WeaponItemDataSO data = _currentWeapon.WeaponData;

        if (ammo == null || !ammo.CanReload())
        {
            return;
        }

        if (_player.Inventory.CountAmmo(data.AmmoType) <= 0)
        {
            return;
        }

        Weapon reloadingWeapon = _currentWeapon;

        bool started = _player.PlayerTimeAction.StartReload(data.ReloadTime, () =>
        {
            if (reloadingWeapon == null)
            {
                return;
            }

            int taken = _player.Inventory.RemoveAmmo(data.AmmoType, ammo.MissingAmmo);
            ammo.CompleteReload(taken);
        });

        if (started)
        {
            StopAiming();

            _isFiring = false;

            _reloadingWeapon = reloadingWeapon;
            ammo.BeginReload();
        }
    }

    private void ReloadEnded()
    {
        if (_reloadingWeapon != null)
        {
            _reloadingWeapon.Ammo.CancelReload();
            _reloadingWeapon = null;
        }
    }

    private void StopAiming()
    {
        _isAiming = false;

        if (_currentWeapon != null)
        {
            _currentWeapon.SetAimState(false);
        }

        if (_camera != null)
        {
            _camera.SetAimToFOV(false);
        }

        if (CursorManager.Instance != null)
        {
            CursorManager.Instance.SetAimStateToCrosshair(false);
        }
    }
}
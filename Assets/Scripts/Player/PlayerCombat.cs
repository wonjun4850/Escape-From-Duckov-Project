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
    private Weapon _currentWeapon;
    private GameObject _currentWeaponObject;
    #endregion

    private void Awake()
    {
        _player = GetComponent<Player>();
    }

    private void OnEnable()
    {
        if (QuickSlotManager.Instance != null)
        {
            QuickSlotManager.Instance.OnHoldWeaponChanged += HoldWeaponChanged;
            HoldWeaponChanged(QuickSlotManager.Instance.HoldWeaponIndex);
        }
    }    

    private void OnDisable()
    {
        if (QuickSlotManager.Instance != null)
        {
            QuickSlotManager.Instance.OnHoldWeaponChanged -= HoldWeaponChanged;
        }
    }

    void Start()
    {
        InputCommandHub.Instance.RegisterValueCommands<bool>("Player.Fire", new ValueCommand<bool>(OnFire));
        InputCommandHub.Instance.RegisterValueCommands<bool>("Player.Aim", new ValueCommand<bool>(OnAim));
        InputCommandHub.Instance.RegisterCommands("Player.Reload", new SimpleCommand(OnReload));

        if (Camera.main != null)
        {
            _camera = Camera.main.GetComponent<IngameCamera>();
        }

        if (_currentWeapon != null) // ~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~이거 어케 할거고
        {
            if (CursorManager.Instance != null)
            {
                CursorManager.Instance.SetActiveWeaponToCrosshair(_currentWeapon);
            }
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
        _currentWeaponItem = null;

        if (_currentWeaponObject != null)
        {
            _currentWeapon.SetAimState(false);
            _currentWeaponObject.SetActive(false);

            Destroy(_currentWeaponObject);
            _currentWeaponObject = null;
            _currentWeapon = null;
        }

        _isAiming = false;
        _isFiring = false;

        if (weaponIndex < 0)
        {
            return;
        }

        ItemInstance item = _player.EquipmentSlot.GetItem(weaponIndex);

        if (item == null || item.ItemData is not WeaponItemDataSO weaponData)
        {
            return;
        }

        _currentWeaponItem = item;
        _currentWeaponObject = Instantiate(_currentWeaponItem.ItemData.ItemPrefab, _weaponLoot);
        _currentWeapon = _currentWeaponObject.GetComponent<Weapon>();

        if (_currentWeapon == null)
        {
            Destroy(_currentWeaponObject);
            _currentWeaponObject = null;
            return;
        }

        _currentWeapon.Init(_currentWeaponItem, _player.gameObject);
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

        _currentWeapon.TryReload();
    }

    #region 외부 호출 함수
    public void ChangeWeapon(Weapon newWeapon)
    {
        if (CursorManager.Instance != null)
        {
            CursorManager.Instance.SetActiveWeaponToCrosshair(_currentWeapon);
        }

        _currentWeapon = newWeapon;

        if (_currentWeapon != null)
        {
            _currentWeapon.SetAimState(_isAiming);
        }

        /*
                _currentWeapon = newWeapon;

                if (CursorManager.Instance != null)
                {
                    CursorManager.Instance.SetActiveWeaponToCrosshair(_currentWeapon);
                }

                if (_currentWeapon != null)
                {
                    _currentWeapon.SetAimState(_isAiming);
                }
        */
    }
    #endregion
}
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    #region 인스펙터
    
    #endregion

    #region 내부 변수
    public event Action<WeaponItemDataSO.EWeaponType> OnWeaponFire;
    public GameObject Owner { get; private set; }
    public bool IsAiming { get; private set; }
    public float FinalSpread { get; private set; }

    private ItemInstance _weaponItem;
    private WeaponShooter _shooter;
    private WeaponAmmo _ammo;
    private WeaponRecoil _recoil;
    private WeaponAudio _audio;
    private IngameCamera _camera;
    private bool _isPlayer;
    #endregion

    #region 프로퍼티
    public WeaponItemDataSO WeaponData => _weaponItem?.ItemData as WeaponItemDataSO;
    public WeaponShooter Shooter => _shooter;
    public WeaponAmmo Ammo => _ammo;
    public WeaponRecoil Recoil => _recoil;
    public WeaponAudio Audio => _audio;
    public ItemInstance WeaponItem => _weaponItem;
    #endregion

    #region 외부 호출 함수
    public void Init(ItemInstance item, GameObject owner)
    {
        _weaponItem = item;
        _shooter = GetComponent<WeaponShooter>();
        _ammo = GetComponent<WeaponAmmo>();
        _recoil = GetComponent<WeaponRecoil>();
        _audio = GetComponent<WeaponAudio>();
        _camera = Camera.main.GetComponent<IngameCamera>();

        Owner = owner;
        _isPlayer = Owner.CompareTag("Player");
        FinalSpread = WeaponData.Spread;

        if (_shooter != null)
        {
            _shooter.Init(this);
        }

        if (_ammo != null)
        {
            _ammo.Init(this);
        }

        if (_recoil != null)
        {
            _recoil.Init(this);
        }

        if (_audio != null)
        {
            _audio.Init(this);
        }

        if (_camera != null && _isPlayer)
        {
            _camera.ActiveWeapon(this);
        }

        if (!_isPlayer)
        {
            float enemySpreadOffset = owner.CompareTag("Boss") ? 0.7f : 1.3f;
            FinalSpread = WeaponData.Spread * enemySpreadOffset;
        }
    }

    public void TryFire(Vector3 target, bool isHeadShot)
    {
        if (_shooter.CanFire())
        {
            if (_ammo.CanFire())
            {
                _shooter.Fire(target, isHeadShot);
                _ammo.ConsumeAmmo();
                OnWeaponFire?.Invoke(WeaponData.WeaponType);

                if (_isPlayer)
                {
                    if (_recoil != null)
                    {
                        _recoil.ApplyRecoil();
                    }

                    if (_camera != null)
                    {
                        _camera.CameraShake();
                    }

                    if (CursorManager.Instance != null)
                    {
                        CursorManager.Instance.FireCrosshairEffect();
                    }
                }
            }

            else
            {
                if (_ammo.CurrentAmmo == 0 && !_ammo.IsReloading && WeaponData.WeaponType != WeaponItemDataSO.EWeaponType.Melee)
                {
                    if (Input.GetMouseButtonDown(0))
                    {
                        if (_audio != null)
                        {
                            _audio.PlayAmmoEmptySound();
                        }
                    }
                }
            }
        }
    }

    public void TryReload()
    {
        _ammo.TryReload();
    }

    public void SetAimState(bool isAiming)
    {
        IsAiming = isAiming;
    }
    #endregion
}
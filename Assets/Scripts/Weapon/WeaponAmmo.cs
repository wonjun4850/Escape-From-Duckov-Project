using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponAmmo : MonoBehaviour
{
    #region 내부 변수
    private Weapon _weapon;
    private bool _isInit = false;
    private bool _isReloading = false;
    public event System.Action OnAmmoChanged;
    #endregion

    #region 프로퍼티
    public bool IsReloading => _isReloading;
    public int CurrentAmmo => _weapon.WeaponItem.CurrentAmmo;
    public int MissingAmmo => _weapon.WeaponData.MagazineSize - CurrentAmmo;
    #endregion

    private IEnumerator CoReload()
    {
        BeginReload();

        yield return new WaitForSeconds(_weapon.WeaponData.ReloadTime);

        CompleteReload(MissingAmmo);
    }

    #region 외부 호출 함수
    public void Init(Weapon weapon)
    {
        _weapon = weapon;
        _isInit = true;
    }

    public void ConsumeAmmo()
    {
        if (_weapon.WeaponData.WeaponType == WeaponItemDataSO.EWeaponType.Melee)
        {
            return;
        }

        if (_weapon.WeaponItem.ConsumeAmmo())
        {
            OnAmmoChanged?.Invoke();
        }
    }

    public bool CanFire()
    {
        if (!_isInit)
        {
            return false;
        }

        if (_weapon.WeaponData.WeaponType == WeaponItemDataSO.EWeaponType.Melee)
        {
            return true;
        }

        return CurrentAmmo > 0 && !_isReloading;
    }

    public bool CanReload()
    {
        if (!_isInit || _isReloading)
        {
            return false;
        }

        if (_weapon.WeaponData.WeaponType == WeaponItemDataSO.EWeaponType.Melee)
        {
            return false;
        }

        return MissingAmmo > 0;
    }

    public void TryReload()
    {
        if (!CanReload())
        {
            return;
        }

        StartCoroutine(CoReload());
    }

    public void BeginReload()
    {
        _isReloading = true;

        if (_weapon.Audio != null)
        {
            _weapon.Audio.PlayReloadStartSound();
        }
    }

    public void CompleteReload(int amount)
    {
        if (amount > 0)
        {
            _weapon.WeaponItem.ReloadAmmo(amount);
            OnAmmoChanged?.Invoke();
        }

        _isReloading = false;

        if (_weapon.Audio != null)
        {
            _weapon.Audio.PlayReloadEndSound();
        }
    }

    public void CancelReload()
    {
        _isReloading = false;
    }
    #endregion
}
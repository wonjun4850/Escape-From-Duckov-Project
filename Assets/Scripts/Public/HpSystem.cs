using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HpSystem : MonoBehaviour, IDamageable
{
    #region 인스펙터
    [Header("플레이어일시 체크")]
    [SerializeField] private bool _isPlayer = false;
    #endregion

    #region 내부 변수
    private SurvivalSystem _survivalSystem;

    private float _baseMaxHealth;
    private float _maxHealth;
    private float _defense;

    private float _currentHP;
    private float _hungerTickTimer;

    private bool _isInit = false;
    private bool _isDead = false;
    #endregion

    #region 프로퍼티
    public bool IsDead => _isDead;
    public bool IsInvincibility { get; set; } = false;
    #endregion

    #region 이벤트
    public event System.Action<float> OnHpChanged;
    public event System.Action OnDead;
    public event System.Action OnDamaged;
    #endregion

    private void Awake()
    {
        _survivalSystem = GetComponent<SurvivalSystem>();
    }

    void Update()
    {
        if (!_isInit || _isDead)
        {
            return;
        }

        if (_isPlayer)
        {
            CheckHungerDamage();
        }
    }    

    private void CheckHungerDamage()
    {
        if (_survivalSystem.GetState().HasFlag(SurvivalSystem.ESurvivalState.Hunger))
        {
            _hungerTickTimer += Time.deltaTime;

            if (_hungerTickTimer >= 3f)
            {
                TakeDamage(1.0f, true);
                _hungerTickTimer = 0f;
            }
        }

        else
        {
            _hungerTickTimer = 0f;
        }
    }

    private void ApplyDamage(float amount, bool ignoreInvincibility = false)
    {
        if (_isDead)
        {
            return;
        }

        if (IsInvincibility && !ignoreInvincibility)
        {
            return;
        }

        float finalDamage = amount * (10f / (10f + _defense));

        _currentHP -= finalDamage;
        _currentHP = Mathf.Clamp(_currentHP, 0, _maxHealth);

        OnDamaged?.Invoke();
        OnHpChanged?.Invoke(GetHpRatio());

        if (_currentHP <= 0)
        {
            _isDead = true;
            OnDead?.Invoke();
        }
    }

    #region 외부 호출 함수
    public void Init(float max, float current)
    {
        _baseMaxHealth = max;
        _maxHealth = max;
        _currentHP = current;
        _isInit = true;
    }

    public void TakeDamage(float amount)
    {
        ApplyDamage(amount);
    }

    public void TakeDamage(float amount, bool ignoreInvincibility)
    {
        ApplyDamage(amount, ignoreInvincibility);
    }

    public void Heal(float amount)
    {
        if (_isDead)
        {
            return;
        }

        _currentHP += amount;
        _currentHP = Mathf.Clamp(_currentHP, 0, _maxHealth);
        OnHpChanged?.Invoke(GetHpRatio());
    }

    // UI 에서 사용할 함수
    public float GetHpRatio()
    {
        return _currentHP / _maxHealth;
    }

    public float GetCurrentHp()
    {
        return _currentHP;
    }

    public float GetMaxHp()
    {
        return _maxHealth;
    }

    public void SetBonusMaxHealth(float bonus)
    {
        float beforeMaxHealth = _maxHealth;

        _maxHealth = _baseMaxHealth + bonus;

        float maxHealthChange = _maxHealth - beforeMaxHealth;

        if (!_isDead)
        {
            _currentHP = Mathf.Clamp(_currentHP + maxHealthChange, 1f, _maxHealth);
        }

        OnHpChanged?.Invoke(GetHpRatio());
    }

    public void SetDefense(float defense)
    {
        _defense = Mathf.Max(0, defense);
    }
    #endregion
}
using UnityEngine;

public class Enemy : MonoBehaviour
{
    #region 인스펙터
    [Header("무기 생성 위치")]
    [SerializeField] private Transform _weaponLoot;
    #endregion

    #region 내부 변수
    private HpSystem _hpSystem;
    private Weapon _currentWeapon;
    private EnemyAnimation _enemyAnimation;
    private EnemyDataSO _enemyData;
    private LootManager _lootManager;
    #endregion

    #region 프로퍼티
    public EnemyDataSO EnemyData => _enemyData;
    public HpSystem HpSystem => _hpSystem;
    public Weapon CurrentWeapon => _currentWeapon;
    #endregion

    private void Awake()
    {
        _hpSystem = GetComponent<HpSystem>();
        _enemyAnimation = GetComponent<EnemyAnimation>();

        if (_hpSystem == null || _enemyAnimation == null || _weaponLoot == null)
        {
            Debug.LogError("Enemy 겟컴포넌트 오류 : 인스펙터 확인");
            return;
        }
    }

    private void OnEnable()
    {
        if (_hpSystem != null)
        {
            _hpSystem.OnDead += HandleDead;
        }
    }

    private void OnDisable()
    {
        if (_hpSystem != null)
        {
            _hpSystem.OnDead -= HandleDead;
        }
    }

    private void HandleDead()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddKillExp(_enemyData.ExpReward);
        }

        if (_enemyData.ChickenPrefab != null)
        {
            GameObject chicken = Instantiate(_enemyData.ChickenPrefab, transform.position, transform.rotation);

            LootContainer lootContainer = chicken.GetComponent<LootContainer>();

            if (lootContainer != null)
            {
                lootContainer.SetLootManager(_lootManager);
            }

            else
            {
                Debug.LogError("시체프리팹 루트매니저 참조 실패");
            }
        }

        Destroy(gameObject);
    }

    private void CreateWeapon()
    {
        if (_enemyData.WeaponData == null)
        {
            Debug.LogError("적 무기데이터 null");
            return;
        }

        GameObject weaponObj = Instantiate(_enemyData.WeaponData.ItemPrefab, _weaponLoot);

        _currentWeapon = weaponObj.GetComponent<Weapon>();

        if (_currentWeapon == null)
        {
            Debug.LogError("적 무기 weapon 컴포넌트 null");
            return;
        }

        ItemInstance weaponItem = new ItemInstance(_enemyData.WeaponData, 1, 0, true, _enemyData.WeaponData.MagazineSize);

        _currentWeapon.Init(weaponItem, false);
    }

    #region 외부 호출 함수
    public void Init(EnemyDataSO data, LootManager lootManager)
    {
        _enemyData = data;
        _lootManager = lootManager;

        if (_hpSystem != null)
        {
            _hpSystem.Init(_enemyData.BaseMaxHealth, _enemyData.BaseMaxHealth);
        }

        CreateWeapon();
    }
    #endregion
}
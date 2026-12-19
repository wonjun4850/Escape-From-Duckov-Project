using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LootContainer : MonoBehaviour, IInteractable, ISlotCollection
{
    #region 인터페이스 구현
    public void Interact(Player player)
    {
        if (_lootManager == null)
        {
            Debug.LogError("LootContainer 루트매니저 참조 null");
            return;
        }

        _lootManager.OpenContainer(this);
    }

    public string ObjectName => _objectName;

    public bool ShouldOpenInventory => true;

    public ItemInstance GetItem(int index)
    {
        if (index < 0 || index >= _generatedItem.Count)
        {
            return null;
        }

        return _generatedItem[index];
    }

    public void SetItem(int index, ItemInstance item)
    {
        if (index < 0 || index >= _generatedItem.Count)
        {
            return;
        }

        _generatedItem[index] = item;
        OnSlotChanged?.Invoke(index);
    }

    public bool CanSetItem(int index, ItemInstance item)
    {
        return index >= 0 && index < SlotCount;
    }
    #endregion

    public enum EObjectType
    {
        OnlyRandom,
        RandomAndFixed,
        OnlyFixed
    }

    public enum ELootSearchState
    {
        Unsearched,
        Searching,
        Searched,
    }

    #region 인스펙터
    [Header("루트매니저 참조")]
    [SerializeField] private LootManager _lootManager;

    [Header("오브젝트 설정")]
    [SerializeField] private string _objectName = "";
    [SerializeField] private EObjectType _type = EObjectType.OnlyRandom;
    [SerializeField] private int _minRandomLootCount = 2;
    [SerializeField] private int _maxRandomLootCount = 5;
    [SerializeField] private int _slotCount = 5;

    [Header("참조 SO")]
    [SerializeField] private LootTableSO _lootTableSO;
    #endregion

    #region 내부 변수
    private List<ItemInstance> _generatedItem = new List<ItemInstance>();
    private List<ELootSearchState> _searchStates = new List<ELootSearchState>();
    public event System.Action<int> OnSlotChanged;
    private int _searchedCount = 0;
    private bool _isSearched = false;
    public event System.Action OnContainerSearched;
    #endregion

    #region 프로퍼티
    public IReadOnlyList<ItemInstance> GeneratedItem => _generatedItem;
    public IReadOnlyList<ELootSearchState> SearchStates => _searchStates;
    public int SlotCount => _slotCount;
    public bool IsSearched => _isSearched;

    public int UsedSlotCount
    {
        get
        {
            int count = 0;
            for (int i = 0; i < _generatedItem.Count; i++)
            {
                if (_generatedItem[i] != null)
                {
                    count++;
                }
            }
            return count;
        }
    }
    #endregion

    private void Awake()
    {
        Init();
        ContainerSetting();
    }

    private void Init()
    {
        _generatedItem.Clear();
        _searchStates.Clear();

        for (int i = 0; i < _slotCount; i++)
        {
            _generatedItem.Add(null);
            _searchStates.Add(ELootSearchState.Unsearched);
        }
    }

    private void ContainerSetting()
    {
        switch (_type)
        {
            case EObjectType.OnlyRandom:
                GenerateRandomItem();
                break;

            case EObjectType.RandomAndFixed:
                GenerateRandomItem();
                GenerateFixedItem();
                break;

            case EObjectType.OnlyFixed:
                GenerateFixedItem();
                break;

            default:
                Debug.LogError("컨테이너 타입 확인 필요");
                break;
        }
    }

    private void AddGeneratedItem(ItemInstance item)
    {
        for (int i = 0; i < _generatedItem.Count; i++)
        {
            if (_generatedItem[i] != null)
            {
                continue;
            }

            _generatedItem[i] = item;
            _searchStates[i] = ELootSearchState.Unsearched;
            return;
        }

        Debug.LogWarning($"{_objectName}: 컨테이너 슬롯이 부족합니다.");
    }

    private void GenerateRandomItem()
    {
        int randomKind = Random.Range(_minRandomLootCount, _maxRandomLootCount + 1);

        for (int i = 0; i < randomKind; i++)
        {
            if (!LootGenerator.TryGenerateRandomLoot(_lootTableSO, out ItemInstance randomLoot))
            {
                continue;
            }

            AddGeneratedItem(randomLoot);
        }
    }

    private void GenerateFixedItem()
    {
        if (!LootGenerator.TryGenerateFixedLoot(_lootTableSO, out List<ItemInstance> fixedLootList))
        {
            return;
        }

        foreach (ItemInstance item in fixedLootList)
        {
            AddGeneratedItem(item);
        }
    }

    #region 외부 호출 함수
    public void SetGeneratedLootState(int index, ELootSearchState state)
    {
        if (index < 0 || index >= _generatedItem.Count)
        {
            return;
        }

        if (_generatedItem[index] == null)
        {
            return;
        }

        _searchStates[index] = state;

        if (state == ELootSearchState.Searched)
        {
            _generatedItem[index].SetSearched(true);
            _searchedCount++;
        }

        if (_searchedCount >= UsedSlotCount && !_isSearched)
        {
            _isSearched = true;
            OnContainerSearched?.Invoke();
        }
    }

    public ELootSearchState GetSearchState(int index)
    {
        if (index < 0 || index >= _generatedItem.Count)
        {
            return ELootSearchState.Unsearched;
        }

        ItemInstance item = _generatedItem[index];

        if (item == null)
        {
            return ELootSearchState.Unsearched;
        }

        if (item.IsSearched)
        {
            return ELootSearchState.Searched;
        }

        return _searchStates[index];
    }

    public void SetLootManager(LootManager lootManager)
    {
        _lootManager = lootManager;
    }
    #endregion
}
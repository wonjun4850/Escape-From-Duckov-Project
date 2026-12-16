using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ItemTransferHandler : MonoBehaviour
{
    #region 인스펙터
    [Header("아이템 분할 UI 참조")]
    [SerializeField] private UI_ItemSplit _uiItemSplit;

    [Header("월드 아이템 프리팹")]
    [SerializeField] private WorldItem _worldItemPrefab;

    [Header("아이템 드롭 연출 설정")]
    [SerializeField] private float _dropSpawnPointForwardOffset = 0.5f;
    [SerializeField] private float _dropSpawnPointHeightOffset = 0.01f;
    [SerializeField] private float _dropSpawnPointSideOffset = 0.2f;
    [SerializeField] private float _dropThrowForceMin = 2f;
    [SerializeField] private float _dropThrowForceMax = 5f;
    [SerializeField] private float _dropUpwardForce = 2f;
    #endregion

    #region 내부 변수
    public static ItemTransferHandler Instance { get; private set; }
    public event System.Action OnItemTransferCompleted;
    private Player _player;
    #endregion

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        InputCommandHub.Instance.RegisterCommands("Ui.QuickMoveItem", new SimpleCommand(OnQuickMoveItem));
        InputCommandHub.Instance.RegisterCommands("Ui.DropItem", new SimpleCommand(OnDropItem));
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }

        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Lobby")
        {
            Destroy(gameObject);
            return;
        }
    }

    private void OnQuickMoveItem()
    {
        UI_SlotBase slot = UI_SlotBase.HoveredSlot;

        if (slot == null)
        {
            return;
        }

        slot.QuickMove();
    }

    private void OnDropItem()
    {
        UI_SlotBase slot = UI_SlotBase.HoveredSlot;

        if (slot == null)
        {
            return;
        }

        DropItem(slot.SlotCollection, slot.SlotIndex);
    }

    #region 외부 호출 함수
    public bool MoveItem(ISlotCollection source, int sourceIndex, ISlotCollection target, int targetIndex)
    {
        if (source == null || target == null)
        {
            return false;
        }

        if (source == target && sourceIndex == targetIndex)
        {
            return false;
        }

        if (sourceIndex < 0 || sourceIndex >= source.SlotCount || targetIndex < 0 || targetIndex >= target.SlotCount)
        {
            return false;
        }

        ItemInstance sourceItem = source.GetItem(sourceIndex);
        ItemInstance targetItem = target.GetItem(targetIndex);

        if (sourceItem == null)
        {
            return false;
        }

        if (!target.CanSetItem(targetIndex, sourceItem))
        {
            return false;
        }

        if (!source.CanSetItem(sourceIndex, targetItem))
        {
            return false;
        }

        if (targetItem == null && source is EquipmentSlot equipmentSource && !equipmentSource.CanUnequip(sourceIndex, target))
        {
            return false;
        }

        if (targetItem == null)
        {
            target.SetItem(targetIndex, sourceItem);
            source.SetItem(sourceIndex, null);
            OnItemTransferCompleted?.Invoke();
            return true;
        }

        if (sourceItem.ItemData.ItemId == targetItem.ItemData.ItemId)
        {
            int remain = targetItem.AddAmountAndGetRemaining(sourceItem.Amount);

            int movedAmount = sourceItem.Amount - remain;

            if (movedAmount <= 0)
            {
                return false;
            }

            sourceItem.Consume(movedAmount);

            if (sourceItem.IsDepleted())
            {
                source.SetItem(sourceIndex, null);
            }

            else
            {
                source.SetItem(sourceIndex, sourceItem);
            }

            target.SetItem(targetIndex, targetItem);
            OnItemTransferCompleted?.Invoke();
            return true;
        }

        source.SetItem(sourceIndex, targetItem);
        target.SetItem(targetIndex, sourceItem);
        OnItemTransferCompleted?.Invoke();
        return true;
    }

    public bool AutoMoveItem(ISlotCollection source, int sourceIndex, ISlotCollection target)
    {
        if (source == null || target == null || source == target)
        {
            return false;
        }

        if (sourceIndex < 0 || sourceIndex >= source.SlotCount)
        {
            return false;
        }

        ItemInstance sourceItem = source.GetItem(sourceIndex);

        if (sourceItem == null)
        {
            return false;
        }

        if (!source.CanSetItem(sourceIndex, null))
        {
            return false;
        }

        if (source is EquipmentSlot equipmentSource && !equipmentSource.CanUnequip(sourceIndex, target))
        {
            return false;
        }

        int totalMovedAmount = 0;

        for (int i = 0; i < target.SlotCount; i++)
        {
            if (!target.CanSetItem(i, sourceItem))
            {
                continue;
            }

            ItemInstance targetItem = target.GetItem(i);

            if (targetItem == null)
            {
                continue;
            }

            if (targetItem.ItemData.ItemId != sourceItem.ItemData.ItemId)
            {
                continue;
            }

            int remain = targetItem.AddAmountAndGetRemaining(sourceItem.Amount);
            int movedAmount = sourceItem.Amount - remain;

            if (movedAmount <= 0)
            {
                continue;
            }

            sourceItem.Consume(movedAmount);
            totalMovedAmount += movedAmount;
            target.SetItem(i, targetItem);

            if (sourceItem.IsDepleted())
            {
                source.SetItem(sourceIndex, null);
                OnItemTransferCompleted?.Invoke();
                return true;
            }
        }

        for (int i = 0; i < target.SlotCount; i++)
        {
            if (!target.CanSetItem(i, sourceItem))
            {
                continue;
            }

            if (target.GetItem(i) != null)
            {
                continue;
            }

            target.SetItem(i, sourceItem);
            source.SetItem(sourceIndex, null);
            OnItemTransferCompleted?.Invoke();
            return true;
        }

        source.SetItem(sourceIndex, sourceItem);

        if (totalMovedAmount > 0)
        {
            OnItemTransferCompleted?.Invoke();
        }

        return totalMovedAmount > 0;
    }

    public void SplitItem(ISlotCollection source, int sourceIndex, ISlotCollection target, int targetIndex, int splitAmount)
    {
        if (source == null || target == null)
        {
            return;
        }

        if (source == target && sourceIndex == targetIndex)
        {
            return;
        }

        if (sourceIndex < 0 || sourceIndex >= source.SlotCount || targetIndex < 0 || targetIndex >= target.SlotCount)
        {
            return;
        }

        ItemInstance sourceItem = source.GetItem(sourceIndex);
        ItemInstance targetItem = target.GetItem(targetIndex);

        if (sourceItem == null)
        {
            return;
        }

        if (targetItem != null)
        {
            return;
        }

        if (splitAmount <= 0 || splitAmount >= sourceItem.Amount)
        {
            return;
        }

        ItemInstance splitItem = new ItemInstance(sourceItem.ItemData, splitAmount, sourceItem.RemainingUse, sourceItem.IsSearched);

        if (!target.CanSetItem(targetIndex, splitItem))
        {
            return;
        }

        if (!sourceItem.Consume(splitAmount))
        {
            return;
        }

        source.SetItem(sourceIndex, sourceItem);
        target.SetItem(targetIndex, splitItem);
        OnItemTransferCompleted?.Invoke();
    }

    public void StartSplit(ISlotCollection source, int sourceIndex, ISlotCollection target, int targetIndex, ItemInstance item)
    {
        if (source == null || target == null || item == null)
        {
            return;
        }

        if (item.Amount < 2)
        {
            return;
        }

        if (target.GetItem(targetIndex) != null)
        {
            return;
        }

        _uiItemSplit.StartSplit(source, sourceIndex, target, targetIndex, item);
    }

    public void StartSplit(ISlotCollection source, int sourceIndex, ItemInstance item)
    {
        if (source == null || item == null || item.Amount < 2)
        {
            return;
        }

        for (int i = 0; i < source.SlotCount; i++)
        {
            if (source.GetItem(i) != null)
            {
                continue;
            }

            _uiItemSplit.StartSplit(source, sourceIndex, source, i, item);
            return;
        }
    }

    public void DropItem(ISlotCollection source, int sourceIndex)
    {
        if (source == null || _player == null || _player.Inventory == null)
        {
            return;
        }

        if (sourceIndex < 0 || sourceIndex >= source.SlotCount)
        {
            return;
        }

        ItemInstance item = source.GetItem(sourceIndex);

        if (item == null)
        {
            return;
        }

        if (!source.CanSetItem(sourceIndex, null))
        {
            return;
        }

        Vector3 forward = _player.transform.forward;
        Vector3 right = _player.transform.right;
        float sideOffset = Random.Range(-_dropSpawnPointSideOffset, _dropSpawnPointSideOffset);

        Vector3 spawnPosition = _player.transform.position + forward * _dropSpawnPointForwardOffset + right * sideOffset + Vector3.up * _dropSpawnPointHeightOffset;

        if (_worldItemPrefab == null)
        {
            Debug.LogError("ItemTransferHandler 월드 아이템 프리팹 Null");
            return;
        }

        WorldItem worldItem = Instantiate(_worldItemPrefab, spawnPosition, _worldItemPrefab.transform.rotation);

        if (worldItem == null)
        {
            Debug.LogError("ItemTransferHandler worldItem Null");
            return;
        }

        worldItem.Init(item);

        float throwForce = Random.Range(_dropThrowForceMin, _dropThrowForceMax);
        worldItem.Throw(forward, throwForce, _dropUpwardForce);

        source.SetItem(sourceIndex, null);
        OnItemTransferCompleted?.Invoke();
    }

    public void SetPlayer(Player player)
    {
        _player = player;
    }
    #endregion
}
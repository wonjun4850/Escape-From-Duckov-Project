using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ItemTransferHandler : MonoBehaviour
{
    #region 인스펙터

    #endregion

    #region 내부 변수
    public static ItemTransferHandler Instance { get; private set; }
    public event System.Action OnItemTransferCompleted;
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

        
    }

    #region 외부 호출 함수
    public void MoveItem(ISlotCollection source, int sourceIndex, ISlotCollection target, int targetIndex)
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

        if (targetItem == null)
        {
            target.SetItem(targetIndex, sourceItem);
            source.SetItem(sourceIndex, null);
            OnItemTransferCompleted?.Invoke();
            return;
        }

        if (sourceItem.ItemData.ItemId == targetItem.ItemData.ItemId)
        {
            int remain = targetItem.AddAmountAndGetRemaining(sourceItem.Amount);

            int movedAmount = sourceItem.Amount - remain;

            if (movedAmount <= 0)
            {
                return;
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
            return;
        }

        source.SetItem(sourceIndex, targetItem);
        target.SetItem(targetIndex, sourceItem);
        OnItemTransferCompleted?.Invoke();
    }

    public void AutoMoveItem(ISlotCollection source, int sourceIndex, ISlotCollection target)
    {
        if (source == null || target == null || source == target)
        {
            return;
        }

        if (sourceIndex < 0 || sourceIndex >= source.SlotCount)
        {
            return;
        }

        ItemInstance sourceItem = source.GetItem(sourceIndex);

        if (sourceItem == null)
        {
            return;
        }

        int totalMovedAmount = 0;

        for (int i = 0; i < target.SlotCount; i++)
        {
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
                return;
            }
        }

        for (int i = 0; i < target.SlotCount; i++)
        {
            if (target.GetItem(i) != null)
            {
                continue;
            }

            target.SetItem(i, sourceItem);
            source.SetItem(sourceIndex, null);
            OnItemTransferCompleted?.Invoke();
            return;
        }

        source.SetItem(sourceIndex, sourceItem);

        if (totalMovedAmount > 0)
        {
            OnItemTransferCompleted?.Invoke();
        }
    }
    #endregion
}
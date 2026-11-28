using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class UI_Inventory : MonoBehaviour
{
    #region 인스펙터

    [Header("슬롯 프리팹")]
    [SerializeField] private GameObject _slotPrefab;
    [SerializeField] private Transform _slotParent;

    [Header("캔버스 그룹")]
    [SerializeField] private CanvasGroup _canvasGroup;

    [Header("이동 설정")]
    [SerializeField] private RectTransform _inventoryRect;
    [SerializeField] private Vector2 _inventoryStartPos;
    [SerializeField] private Vector2 _inventoryEndPos;

    [Header("시간 설정")]
    [SerializeField] private float _duration = 0.25f;
    #endregion

    #region 내부 변수
    private List<UI_InventorySlot> _slots = new List<UI_InventorySlot>();
    private Inventory _inventory;
    private Sequence _sq;
    private ISlotCollection _quickMoveTarget;
    #endregion

    private void Awake()
    {
        _inventoryRect.anchoredPosition = _inventoryStartPos;
        _canvasGroup.alpha = 0f;
    }

    private void OnDestroy()
    {
        _sq?.Kill();
        UnsubscribeInventory();
    }

    #region 인벤토리 데이터 관리
    private void UpdateSlots(Inventory inventory)
    {
        int targetCount = inventory.InventorySlots.Count;

        while (_slots.Count < targetCount)
        {
            GameObject obj = Instantiate(_slotPrefab, _slotParent);

            UI_InventorySlot slot = obj.GetComponent<UI_InventorySlot>();

            slot.SetSlotCollection(inventory);
            slot.SetIndex(_slots.Count);
            slot.SetInventoryUI(this);
            _slots.Add(slot);
        }

        while (_slots.Count > targetCount)
        {
            int lastIndex = _slots.Count - 1;

            Destroy(_slots[lastIndex].gameObject);
            _slots.RemoveAt(lastIndex);
        }

        for (int i = 0; i < _slots.Count; i++)
        {
            _slots[i].SetSlotCollection(inventory);
            _slots[i].SetIndex(i);
        }
    }

    private void UnsubscribeInventory()
    {
        if (_inventory != null)
        {
            _inventory.OnSlotChanged -= SlotChanged;
            _inventory = null;
        }
    }

    private void SlotChanged(int index)
    {
        RefreshSlot(_inventory, index);
    }

    private void RefreshSlot(Inventory inventory, int index)
    {
        if (inventory == null)
        {
            return;
        }

        if (index < 0 || index >= inventory.SlotCount)
        {
            return;
        }

        UI_InventorySlot slot = _slots[index];
        ItemInstance item = inventory.GetItem(index);

        slot.ClearSlot();

        if (item != null)
        {
            slot.SetSlot(item);
        }
    }
    #endregion

    #region 화면 연출
    public void Open()
    {
        _sq?.Kill();

        InputDispatcher.Instance.ChangeActionMap("Ui");
        CursorManager.Instance.SetCursorByScene("Ui");
        SoundManager.Instance.PlaySFX("Inventory_Open");

        gameObject.SetActive(true);

        _canvasGroup.alpha = 0f;

        _sq = DOTween.Sequence();
        _sq.SetUpdate(true);
        _sq.Join(_canvasGroup.DOFade(1f, _duration));
        _sq.Join(_inventoryRect.DOAnchorPos(_inventoryEndPos, _duration));
    }

    public void Close()
    {
        _sq?.Kill();

        InputDispatcher.Instance.ChangeActionMap("Ingame");
        CursorManager.Instance.SetCursorByScene("Ingame");
        SoundManager.Instance.PlaySFX("Inventory_Close");

        _sq = DOTween.Sequence();
        _sq.SetUpdate(true);
        _sq.Join(_canvasGroup.DOFade(0f, _duration));
        _sq.Join(_inventoryRect.DOAnchorPos(_inventoryStartPos, _duration));

        _sq.OnComplete(() =>
        {
            gameObject.SetActive(false);
            _sq = null;
        });
    }
    #endregion

    #region 외부 호출 함수
    public void Setup(Inventory inventory)
    {
        UnsubscribeInventory();

        _inventory = inventory;

        if (_inventory == null)
        {
            Debug.LogError("_inventory = null 확인 필요");
            return;
        }

        UpdateSlots(_inventory);

        _inventory.OnSlotChanged += SlotChanged;

        for (int i = 0; i < _slots.Count; i++)
        {
            RefreshSlot(_inventory, i);
        }
    }

    public void QuickMoveItem(int slotIndex)
    {
        if (_inventory == null || _quickMoveTarget == null)
        {
            return;
        }

        if (ItemTransferHandler.Instance == null)
        {
            return;
        }

        ItemTransferHandler.Instance.AutoMoveItem(_inventory, slotIndex, _quickMoveTarget);
    }

    public void SetQuickMoveTarget(ISlotCollection target)
    {
        _quickMoveTarget = target;
    }
    #endregion
}
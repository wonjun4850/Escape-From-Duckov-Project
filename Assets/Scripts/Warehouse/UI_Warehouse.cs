using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class UI_Warehouse : MonoBehaviour
{
    #region 인스펙터
    [Header("슬롯 프리팹")]
    [SerializeField] private GameObject _slotPrefab;
    [SerializeField] private Transform _slotParent;

    [Header("컨테이너 이동 설정")]
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private RectTransform _warehouseRect;
    [SerializeField] private Vector2 _warehouseStartPos;
    [SerializeField] private Vector2 _warehouseEndPos;

    [Header("연출 시간")]
    [SerializeField] private float _duration = 0.25f;

    [Header("버튼 참조")]
    [SerializeField] private UI_WarehousePageButton _pagebutton;
    #endregion

    #region 내부 변수
    private WarehouseManager _warehouseManager;
    private Warehouse _warehouse;
    private List<UI_WarehouseSlot> _slots = new List<UI_WarehouseSlot>();
    private Sequence _sq;
    private const int SLOTS_PER_PAGE = 35;
    private int _currentPage = 0;
    private int _totalPages = 0;
    #endregion

    #region 프로퍼티
    public int TotalPages => _totalPages;
    #endregion

    private void Awake()
    {
        _warehouseManager = GetComponentInParent<WarehouseManager>();
        _warehouseRect.anchoredPosition = _warehouseStartPos;
        _canvasGroup.alpha = 0f;
    }

    private void OnDestroy()
    {
        _sq?.Kill();
    }

    private void UpdateSlots(Warehouse warehouse)
    {
        if (warehouse == null)
        {
            return;
        }

        _totalPages = Mathf.CeilToInt((float)warehouse.SlotCount / SLOTS_PER_PAGE);

        int currentPageToIndex = _currentPage * SLOTS_PER_PAGE;
        int remainingSlots = warehouse.SlotCount - currentPageToIndex;
        int targetCount = Mathf.Min(remainingSlots, SLOTS_PER_PAGE);

        while (targetCount > _slots.Count)
        {
            GameObject obj = Instantiate(_slotPrefab, _slotParent);

            UI_WarehouseSlot slot = obj.GetComponent<UI_WarehouseSlot>();

            slot.SetSlotCollection(warehouse);
            slot.SetWarehouseManager(_warehouseManager);
            _slots.Add(slot);
        }

        while (targetCount < _slots.Count)
        {
            int lastIndex = _slots.Count - 1;

            Destroy(_slots[lastIndex].gameObject);
            _slots.RemoveAt(lastIndex);
        }

        for (int i = 0; i < _slots.Count; i++)
        {
            int activeIndex = currentPageToIndex + i;

            _slots[i].SetSlotCollection(warehouse);
            _slots[i].SetIndex(activeIndex);

            RefreshSlot(warehouse, activeIndex);
        }

        _pagebutton.UpdatePageButtons();
    }

    private void UnsubscribeWarehouse()
    {
        if (_warehouse != null)
        {
            _warehouse.OnSlotChanged -= SlotChanged;
            _warehouse = null;
        }
    }

    private void SlotChanged(int index)
    {
        RefreshSlot(_warehouse, index);
    }

    private void RefreshSlot(Warehouse warehouse, int index)
    {
        if (warehouse == null)
        {
            return;
        }

        if (index < 0 || index >= warehouse.SlotCount)
        {
            return;
        }

        int visibleIndex = index - (_currentPage * SLOTS_PER_PAGE);

        if (visibleIndex < 0 || visibleIndex >= _slots.Count)
        {
            return;
        }

        UI_WarehouseSlot slot = _slots[visibleIndex];
        ItemInstance item = warehouse.GetItem(index);

        slot.ClearSlot();

        if (item != null)
        {
            slot.SetSlot(item);
        }
    }

    private void ShowTransition()
    {
        _sq?.Kill();

        _sq = DOTween.Sequence();
        _sq.SetUpdate(true);
        _sq.Join(_canvasGroup.DOFade(1f, _duration));
        _sq.Join(_warehouseRect.DOAnchorPos(_warehouseEndPos, _duration));
    }

    private void HideTransition()
    {
        _sq?.Kill();

        _sq = DOTween.Sequence();
        _sq.SetUpdate(true);
        _sq.Join(_canvasGroup.DOFade(0f, _duration));
        _sq.Join(_warehouseRect.DOAnchorPos(_warehouseStartPos, _duration));

        _sq.OnComplete(() =>
        {
            gameObject.SetActive(false);
            _sq = null;
        });
    }

    #region 외부 호출 함수
    public void Setup(Warehouse warehouse)
    {
        UnsubscribeWarehouse();

        _warehouse = warehouse;

        if (warehouse == null)
        {
            Debug.LogError("_warehouse = null 확인 필요");
            return;
        }

        UpdateSlots(_warehouse);

        _warehouse.OnSlotChanged += SlotChanged;

        for (int i = 0; i < _slots.Count; i++)
        {
            RefreshSlot(_warehouse, i);
        }
    }

    public void Open()
    {
        gameObject.SetActive(true);
        ShowTransition();
    }

    public void Close()
    {
        if (!gameObject.activeSelf)
        {
            return;
        }

        HideTransition();
    }

    public void ChangePage(int page)
    {
        if (page < 0 || page >= _totalPages)
        {
            return;
        }

        _currentPage = page;
        UpdateSlots(_warehouse);
    }
    #endregion
}
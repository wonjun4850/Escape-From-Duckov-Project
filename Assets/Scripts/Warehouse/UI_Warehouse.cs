using DG.Tweening;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using static ConsumableItemDataSO;

public class UI_Warehouse : MonoBehaviour
{
    public enum EWarehouseFilter
    {
        All,
        Weapon,
        Ammo,
        Armor,
        Totem,
        Recovery,
        Food,
        Material,
    }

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
    [SerializeField] private UI_WarehouseFilterSelector _filterSelector;
    [SerializeField] private UI_WarehousePageSelector _pageSelector;
    [SerializeField] private GameObject _arrangeButton;

    [Header("수량 갱신")]
    [SerializeField] private TextMeshProUGUI _countText;

    [Header("스크롤 라인 참조")]
    [SerializeField] private ItemInfoScrollLineController _scrollLineController;
    #endregion

    #region 내부 변수
    private WarehouseManager _warehouseManager;
    private Warehouse _warehouse;
    private List<UI_WarehouseSlot> _slots = new List<UI_WarehouseSlot>();
    private Sequence _sq;
    private const int SLOTS_PER_PAGE = 35;
    private int _currentPage = 0;
    private int _totalPages = 0;
    private EWarehouseFilter _currentFilter = EWarehouseFilter.All;
    private List<int> _listFilter = new List<int>();
    #endregion

    #region 프로퍼티
    public int TotalPages => _totalPages;
    #endregion

    private void Awake()
    {
        _warehouseManager = GetComponentInParent<WarehouseManager>();
        _warehouseRect.anchoredPosition = _warehouseStartPos;
        _canvasGroup.alpha = 0f;
        _canvasGroup.blocksRaycasts = false;
        gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        _sq?.Kill();
    }

    private void OnEnable()
    {
        if (_filterSelector != null)
        {
            _filterSelector.OnFilterChanged += FilterChanged;
        }

        if (_pageSelector != null)
        {
            _pageSelector.OnPageChanged += PageChanged;
        }
    }

    private void OnDisable()
    {
        if (_filterSelector != null)
        {
            _filterSelector.OnFilterChanged -= FilterChanged;
        }

        if (_pageSelector != null)
        {
            _pageSelector.OnPageChanged -= PageChanged;
        }
    }

    private void UpdateSlots(Warehouse warehouse)
    {
        if (warehouse == null)
        {
            return;
        }

        int startIndex = _currentPage * SLOTS_PER_PAGE;
        int totalSlots = _currentFilter == EWarehouseFilter.All ? warehouse.SlotCount : _listFilter.Count;
        int remainingSlots = totalSlots - startIndex;
        int targetCount = Mathf.Clamp(remainingSlots, 0, SLOTS_PER_PAGE);

        _totalPages = Mathf.CeilToInt((float)totalSlots / SLOTS_PER_PAGE);
        _pageSelector.ActivePage(_totalPages);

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
            int activeIndex = _currentFilter == EWarehouseFilter.All ? startIndex + i : _listFilter[startIndex + i];

            _slots[i].SetSlotCollection(warehouse);
            _slots[i].SetIndex(activeIndex);

            RefreshSlot(warehouse, activeIndex);
        }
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
        if (_currentFilter == EWarehouseFilter.All)
        {
            RefreshSlot(_warehouse, index);
        }

        else
        {
            FilterItems();

            int totalPages = Mathf.CeilToInt((float)_listFilter.Count / SLOTS_PER_PAGE);

            if (_currentPage >= totalPages)
            {
                _currentPage = Mathf.Max(0, totalPages - 1);
            }

            UpdateSlots(_warehouse);
        }

        UpdateCurrentItemCount();
    }

    private void RefreshSlot(Warehouse warehouse, int index)
    {
        if (warehouse == null)
        {
            return;
        }

        int visibleIndex;

        if (_currentFilter == EWarehouseFilter.All)
        {
            visibleIndex = index - (_currentPage * SLOTS_PER_PAGE);
        }

        else
        {
            int filterIndex = _listFilter.IndexOf(index);

            if (filterIndex < 0)
            {
                return;
            }

            visibleIndex = filterIndex - (_currentPage * SLOTS_PER_PAGE);
        }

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

        gameObject.SetActive(true);
        _sq = DOTween.Sequence();
        _sq.SetUpdate(true);
        _sq.Join(_canvasGroup.DOFade(1f, _duration));
        _sq.Join(_warehouseRect.DOAnchorPos(_warehouseEndPos, _duration));
        _sq.OnComplete(() =>
        {
            _canvasGroup.blocksRaycasts = true;

            if (_scrollLineController != null)
            {
                _scrollLineController.SetActiveScrollLine(true);
            }
        });
    }

    private void HideTransition()
    {
        _sq?.Kill();

        if (_scrollLineController != null)
        {
            _scrollLineController.SetActiveScrollLine(false);
        }

        _canvasGroup.blocksRaycasts = false;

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

    private void FilterItems()
    {
        _listFilter.Clear();

        for (int i = 0; i < _warehouse.SlotCount; i++)
        {
            ItemInstance item = _warehouse.GetItem(i);

            if (item == null)
            {
                continue;
            }

            switch (_currentFilter)
            {
                case EWarehouseFilter.Weapon:
                    if (item.ItemData.ItemType == BaseItemDataSO.EType.Weapon)
                    {
                        _listFilter.Add(i);
                    }
                    break;

                case EWarehouseFilter.Armor:
                    if (item.ItemData.ItemType == BaseItemDataSO.EType.Armor)
                    {
                        _listFilter.Add(i);
                    }
                    break;

                case EWarehouseFilter.Totem:
                    if (item.ItemData.ItemType == BaseItemDataSO.EType.Totem)
                    {
                        _listFilter.Add(i);
                    }
                    break;

                case EWarehouseFilter.Material:
                    if (item.ItemData.ItemType == BaseItemDataSO.EType.Material)
                    {
                        _listFilter.Add(i);
                    }
                    break;

                case EWarehouseFilter.Ammo:
                    if (item.ItemData.ItemType == BaseItemDataSO.EType.Ammo)
                    {
                        _listFilter.Add(i);
                    }
                    break;

                case EWarehouseFilter.Recovery:
                    if (item.ItemData is ConsumableItemDataSO Recovery && Recovery.ConsumableType == EConsumableType.Recovery)
                    {
                        _listFilter.Add(i);
                    }
                    break;

                case EWarehouseFilter.Food:
                    if (item.ItemData is ConsumableItemDataSO food && food.ConsumableType == EConsumableType.Food)
                    {
                        _listFilter.Add(i);
                    }
                    break;
            }
        }
    }

    private void SetFilter(EWarehouseFilter filter)
    {
        if (_warehouse == null)
        {
            return;
        }

        _currentFilter = filter;
        _currentPage = 0;
        IngameUIManager.Instance.HideItemInfo();
        IngameUIManager.Instance.HideItemContextMenu();
        FilterItems();
        UpdateSlots(_warehouse);
        _pageSelector.SelectPage(0);
        _arrangeButton.SetActive(filter == EWarehouseFilter.All);
    }

    private void SetPage(int page)
    {
        if (page < 0 || page >= _totalPages)
        {
            return;
        }

        _currentPage = page;
        IngameUIManager.Instance.HideItemInfo();
        IngameUIManager.Instance.HideItemContextMenu();
        UpdateSlots(_warehouse);
    }

    private void FilterChanged(int index)
    {
        SetFilter((EWarehouseFilter)index);
    }

    private void PageChanged(int index)
    {
        SetPage(index);
    }

    private void UpdateCurrentItemCount()
    {
        if (_warehouse == null)
        {
            return;
        }

        _countText.text = $"( {_warehouse.UsedSlotCount} / {_warehouse.SlotCount} )";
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
        SetFilter(EWarehouseFilter.All);
        _filterSelector.SelectButton((int)EWarehouseFilter.All);
        _pageSelector.SelectPage(0);
        UpdateCurrentItemCount();
        _arrangeButton.SetActive(true);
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
    #endregion

    #region 버튼 함수
    public void OnClickArrangeButton()
    {
        if (_warehouse.CanArrange)
        {
            _warehouse.Arrange();
            IngameUIManager.Instance.HideItemInfo();
            IngameUIManager.Instance.HideItemContextMenu();
        }
    }
    #endregion
}
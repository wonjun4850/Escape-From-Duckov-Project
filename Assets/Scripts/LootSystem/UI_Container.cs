using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;
using DG.Tweening;

public class UI_Container : MonoBehaviour
{
    #region 인스펙터
    [Header("슬롯 프리팹")]
    [SerializeField] private GameObject _slotPrefab;
    [SerializeField] private Transform _slotParent;

    [Header("컨테이너 정보")]
    [SerializeField] private TextMeshProUGUI _headerText;
    [SerializeField] private TextMeshProUGUI _middleText;
    [SerializeField] private TextMeshProUGUI _countText;

    [Header("서칭시간SO 참조")]
    [SerializeField] private SearchTimeSettingSO _searchTimeSettingSO;

    [Header("컨테이너 이동 설정")]
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private RectTransform _containerRect;
    [SerializeField] private Vector2 _containerStartPos;
    [SerializeField] private Vector2 _containerEndPos;

    [Header("연출 시간")]
    [SerializeField] private float _duration = 0.25f;
    #endregion

    #region 내부 변수
    private LootManager _lootManager;
    private List<UI_ContainerSlot> _slots = new List<UI_ContainerSlot>();
    private CancellationTokenSource _cts;
    private CancellationToken _token;
    private LootContainer _currentContainer;
    private Sequence _sq;
    #endregion

    private void Awake()
    {
        _lootManager = GetComponentInParent<LootManager>();
        _containerRect.anchoredPosition = _containerStartPos;
        _canvasGroup.alpha = 0f;
    }

    private void OnEnable()
    {
        CreateCancellationTokenSource();
    }

    private void OnDisable()
    {
        CancelJobs();
        UnsubscribeContainer();

        if (_cts != null)
        {
            _cts.Dispose();
            _cts = null;
        }
    }

    private void OnDestroy()
    {
        _sq?.Kill();
    }

    private void CreateCancellationTokenSource()
    {
        _cts = new CancellationTokenSource();
        _token = _cts.Token;
    }

    private void CancelJobs()
    {
        if (_cts == null)
        {
            return;
        }

        if (!_cts.IsCancellationRequested)
        {
            _cts.Cancel();
        }
    }

    private async UniTaskVoid SearchItemAsync(CancellationToken token, LootContainer container)
    {
        int repeat = Mathf.Min(container.GeneratedItem.Count, _slots.Count);
        int currentSearchingIndex = -1;

        try
        {
            for (int i = 0; i < repeat; i++)
            {
                ItemInstance item = container.GeneratedItem[i];

                if (item == null)
                {
                    continue;
                }

                if (container.GetSearchState(i) != LootContainer.ELootSearchState.Unsearched)
                {
                    continue;
                }

                currentSearchingIndex = i;

                int price = item.ItemData.ItemPrice;
                float searchTime = _searchTimeSettingSO.GetSearchTime(price);

                container.SetGeneratedLootState(i, LootContainer.ELootSearchState.Searching);
                _slots[i].SetSearchState(LootContainer.ELootSearchState.Searching);

                while (searchTime > 0f)
                {
                    searchTime -= Time.deltaTime;
                    await UniTask.Yield(PlayerLoopTiming.Update, token);
                }

                container.SetGeneratedLootState(i, LootContainer.ELootSearchState.Searched);
                _slots[i].SetSearchState(LootContainer.ELootSearchState.Searched);
                _slots[i].PlayPunchAnim();

                currentSearchingIndex = -1;
            }
        }
        catch (OperationCanceledException)
        {
            if (currentSearchingIndex >= 0)
            {
                container.SetGeneratedLootState(currentSearchingIndex, LootContainer.ELootSearchState.Unsearched);
                _slots[currentSearchingIndex].SetSearchState(LootContainer.ELootSearchState.Unsearched);
            }
        }
    }

    private void CreateSlots(int count, LootContainer container)
    {
        foreach (UI_ContainerSlot slot in _slots)
        {
            Destroy(slot.gameObject);
        }

        _slots.Clear();

        for (int i = 0; i < count; i++)
        {
            GameObject obj = Instantiate(_slotPrefab, _slotParent);

            UI_ContainerSlot slot = obj.GetComponent<UI_ContainerSlot>();

            slot.SetSlotCollection(container);
            slot.SetIndex(i);
            slot.SetLootManager(_lootManager);
            _slots.Add(slot);
        }
    }

    private void RefreshSlot(LootContainer container, int index)
    {
        if (container == null)
        {
            return;
        }

        if (index < 0 || index >= _slots.Count)
        {
            return;
        }

        ItemInstance item = container.GeneratedItem[index];

        _slots[index].ClearSlot();

        if (item == null)
        {
            return;
        }

        _slots[index].SetSlot(item);
        _slots[index].SetSearchState(container.GetSearchState(index));
    }

    private void SubscribeContainer(LootContainer container)
    {
        UnsubscribeContainer();

        _currentContainer = container;

        if (_currentContainer != null)
        {
            _currentContainer.OnSlotChanged += SlotChanged;
        }
    }

    private void UnsubscribeContainer()
    {
        if (_currentContainer != null)
        {
            _currentContainer.OnSlotChanged -= SlotChanged;
            _currentContainer = null;
        }
    }

    private void SlotChanged(int index)
    {
        RefreshSlot(_currentContainer, index);
        UpdateCurrentItemCount();
    }

    private void ShowTransition()
    {
        _sq?.Kill();

        _sq = DOTween.Sequence();
        _sq.SetUpdate(true);
        _sq.Join(_canvasGroup.DOFade(1f, _duration));
        _sq.Join(_containerRect.DOAnchorPos(_containerEndPos, _duration));
    }

    private void HideTransition()
    {
        _sq?.Kill();

        _sq = DOTween.Sequence();
        _sq.SetUpdate(true);
        _sq.Join(_canvasGroup.DOFade(0f, _duration));
        _sq.Join(_containerRect.DOAnchorPos(_containerStartPos, _duration));

        _sq.OnComplete(() =>
        {
            gameObject.SetActive(false);
            _sq = null;
        });
    }

    private void UpdateCurrentItemCount()
    {
        if (_currentContainer == null)
        {
            return;
        }

        _countText.text = $"( {_currentContainer.UsedSlotCount} / {_currentContainer.SlotCount} )";
    }

    #region 외부 호출 함수
    public void Open(LootContainer container)
    {
        if (container == null)
        {
            return;
        }

        gameObject.SetActive(true);

        if (_cts == null || _cts.IsCancellationRequested)
        {
            _cts?.Dispose();
            CreateCancellationTokenSource();
        }

        SubscribeContainer(container);
        CreateSlots(container.SlotCount, container);

        for (int i = 0; i < container.GeneratedItem.Count; i++)
        {
            RefreshSlot(container, i);
        }

        _headerText.text = container.ObjectName;
        _middleText.text = container.ObjectName;
        UpdateCurrentItemCount();
        ShowTransition();
        SearchItemAsync(_token, container).Forget();
    }

    public void Close()
    {
        if (!gameObject.activeSelf)
        {
            return;
        }

        CancelJobs();
        UnsubscribeContainer();
        HideTransition();
    }
    #endregion
}

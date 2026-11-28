using DG.Tweening;
using UnityEngine;

public class UI_ContainerSlot : UI_SlotBase
{
    #region 인스펙터
    [Header("가림막 이미지 오브젝트")]
    [SerializeField] private GameObject _stripeObj;
    [Header("돋보기 이미지 오브젝트")]
    [SerializeField] private RectTransform _magnifierRect;

    [Header("돋보기 연출 설정")]
    [SerializeField] private float _radius = 10f;
    [SerializeField] private float _duration = 0.8f;    
    #endregion

    #region 내부 변수
    private Tween _searchTween;
    private Vector2 _baseMagnifierPosition;
    private LootManager _lootManager;
    #endregion

    #region 프로퍼티
    #endregion

    protected override void Awake()
    {
        base.Awake();

        if (_magnifierRect != null)
        {
            _baseMagnifierPosition = _magnifierRect.anchoredPosition;
        }        
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        StopSearch();        
    }

    protected override void OnCtrlClick()
    {
        if (_lootManager == null)
        {
            return;
        }

        _lootManager.AutoAddItem(SlotCollection, SlotIndex);
    }

    private void PlaySearch()
    {
        if (_magnifierRect == null)
        {
            return;
        }

        StopSearch();

        _searchTween = DOVirtual.Float(0f, 360f, _duration, angle =>
        {
            float radian = angle * Mathf.Deg2Rad;
            _magnifierRect.anchoredPosition = _baseMagnifierPosition + new Vector2(Mathf.Cos(radian) * _radius, Mathf.Sin(radian) * _radius);
        }).SetEase(Ease.Linear).SetLoops(-1, LoopType.Restart);
    }

    private void StopSearch()
    {
        _searchTween?.Kill();
        _searchTween = null;

        if (_magnifierRect != null)
        {
            _magnifierRect.anchoredPosition = _baseMagnifierPosition;
        }
    }

    private void SetCanInteraction(bool value)
    {
        _canMouseInteract = value;
    }

    #region 외부 호출 함수
    public void ClearSlot()
    {
        StopSearch();

        ClearBaseSlot();

        _stripeObj.SetActive(false);        
        _magnifierRect.gameObject.SetActive(false);        
    }

    public void SetSearchState(LootContainer.ELootSearchState state)
    {
        switch (state)
        {
            case LootContainer.ELootSearchState.Unsearched:
                StopSearch();
                StopPunchAnim();
                _stripeObj.SetActive(true);
                _magnifierRect.gameObject.SetActive(false);
                HideItem();
                SetCanInteraction(false);
                break;

            case LootContainer.ELootSearchState.Searching:
                _stripeObj.SetActive(true);
                _magnifierRect.gameObject.SetActive(true);
                HideItem();
                SetCanInteraction(false);
                PlaySearch();
                break;

            case LootContainer.ELootSearchState.Searched:
                _stripeObj.SetActive(false);
                _magnifierRect.gameObject.SetActive(false);
                ShowItem();
                SetCanInteraction(true);
                StopSearch();
                break;
        }
    }

    public void SetLootManager(LootManager lootManager)
    {
        _lootManager = lootManager;
    }
    #endregion
}
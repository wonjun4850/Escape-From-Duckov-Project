using DG.Tweening;
using UnityEngine;

public class UI_EquipmentSlot : UI_SlotBase
{
    #region 인스펙터
    [Space(16)]
    [Header("참조")]
    [SerializeField] private GameObject _defaultObj;
    [SerializeField] private GameObject _typeTextObj;

    [Header("하이라이트 설정")]
    [SerializeField] private CanvasGroup _highlightBorder;
    [SerializeField] private CanvasGroup _equipHighlight;
    [SerializeField] private float _highlightDuration = 0.2f;
    #endregion

    #region 내부 변수
    private EquipmentHandler _equipmentHandler;
    private Tween _highlightTween;
    #endregion

    private void OnEnable()
    {
        OnDragStarted += DragStarted;
        OnDragEnded += DragEnded;
    }

    protected override void OnDisable()
    {
        base.OnDisable();

        OnDragStarted -= DragStarted;
        OnDragEnded -= DragEnded;
        ResetHighlight();
    }

    private void DragStarted(UI_SlotBase source, ItemInstance item)
    {
        if (source == this || item == null || SlotCollection == null)
        {
            return;
        }

        bool canEquip = SlotCollection is EquipmentSlot equipmentSlot && equipmentSlot.CanEquip(SlotIndex, item);
        SetHighlight(canEquip);
    }

    private void DragEnded()
    {
        SetHighlight(false);
    }

    protected override void OnQuickMoveItem()
    {
        _equipmentHandler.TryUnequip(SlotIndex);
    }

    protected override void SetDragCloneVisual()
    {
        base.SetDragCloneVisual();

        OnDragStarted -= DragStarted;
        OnDragEnded -= DragEnded;

        _defaultObj.SetActive(false);
        _typeTextObj.SetActive(false);
        ResetHighlight();
    }

    private void SetHighlight(bool isActive)
    {
        _highlightTween?.Kill();

        float target = isActive ? 1f : 0f;

        Sequence seq = DOTween.Sequence();
        seq.Join(_equipHighlight.DOFade(target, _highlightDuration));
        seq.Join(_highlightBorder.DOFade(target, _highlightDuration));
        _highlightTween = seq;
    }

    private void ResetHighlight()
    {
        _highlightTween?.Kill();
        _highlightTween = null;
        _equipHighlight.alpha = 0f;
        _highlightBorder.alpha = 0f;
    }

    #region 외부 호출 함수
    public void ClearSlot()
    {
        _defaultObj.SetActive(true);
        ClearBaseSlot();
    }

    public override void SetSlot(ItemInstance itemInstance)
    {
        _defaultObj.SetActive(false);
        base.SetSlot(itemInstance);
    }

    public void SetEquipmentHandler(EquipmentHandler equipmentHandler)
    {
        _equipmentHandler = equipmentHandler;
    }
    #endregion
}
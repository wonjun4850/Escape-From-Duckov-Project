using DG.Tweening;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UI_SlotBase : MonoBehaviour, IPointerClickHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerEnterHandler, IPointerExitHandler, IDropHandler
{
    #region 인스펙터
    [Header("슬롯 정보")]
    [SerializeField] protected Image _itemImage;
    [SerializeField] protected TextMeshProUGUI _itemName;
    [SerializeField] protected TextMeshProUGUI _itemAmount;
    [SerializeField] protected GameObject _nameBackGround;
    [SerializeField] protected GameObject _countBackGround;
    [SerializeField] protected RectMask2D _remainingUse;
    [SerializeField] protected Image _selectBorder;

    [Header("아이템 이미지 펀치 연출 설정")]
    [SerializeField] protected bool _useEffect = true;
    [SerializeField] protected float _punchValue = 0.2f;
    [SerializeField] protected float _punchDuration = 0.3f;
    [SerializeField] protected int _vibrato = 2;
    [SerializeField] protected float _elasticity = 1.0f;

    [Header("클론(드래그기능) 설정")]
    [SerializeField] protected bool _useClone = true;
    [SerializeField] protected float _cloneAlphaValue = 0.6f;
    [SerializeField] protected Image _blurImage;
    #endregion

    #region 내부 변수
    protected Tween _punchTween;
    protected Vector3 _baseScale = Vector3.one;
    protected GameObject _dragClone;
    protected Color _originColor;
    protected Material _originMat;
    protected int _slotIndex;
    protected ISlotCollection _slotCollection;
    protected bool _canMouseInteract = true;
    protected Transform _cloneParents;
    protected static event Action<UI_SlotBase, ItemInstance> OnDragStarted;
    protected static event Action OnDragEnded;
    private bool _isDragging;
    #endregion

    #region 프로퍼티
    public int SlotIndex => _slotIndex;
    public ISlotCollection SlotCollection => _slotCollection;
    public static UI_SlotBase HoveredSlot { get; private set; }
    #endregion

    protected virtual void Awake()
    {
        if (_useClone)
        {
            _cloneParents = IngameUIManager.Instance.CloneParents;
        }

        if (_itemImage != null)
        {
            _baseScale = _itemImage.rectTransform.localScale;
        }

        if (_blurImage != null)
        {
            _originColor = _blurImage.color;
            _originMat = _blurImage.material;
        }

        if (_selectBorder != null)
        {
            _selectBorder.gameObject.SetActive(false);
        }
    }

    protected virtual void OnDisable()
    {
        StopPunchAnim();

        if (HoveredSlot == this)
        {
            HoveredSlot = null;

            if (IngameUIManager.Instance != null)
            {
                IngameUIManager.Instance.HideHoverKeyGuide();
            }
        }

        if (_blurImage != null)
        {
            _blurImage.color = _originColor;
            _blurImage.material = _originMat;
        }

        if (_dragClone != null)
        {
            Destroy(_dragClone);
            _dragClone = null;
        }

        if (_selectBorder != null)
        {
            _selectBorder.gameObject.SetActive(false);
        }

        NotifyDragEnded();
    }

    protected void ShowItem()
    {
        _itemImage.gameObject.SetActive(true);
    }

    protected void HideItem()
    {
        _itemImage.gameObject.SetActive(false);
    }

    protected void StopPunchAnim()
    {
        if (!_useEffect)
        {
            return;
        }

        _punchTween?.Kill();
        _punchTween = null;

        if (_itemImage != null)
        {
            _itemImage.transform.localScale = _baseScale;
        }
    }

    protected virtual void SetDragCloneVisual()
    {
        if (_blurImage != null)
        {
            _blurImage.gameObject.SetActive(false);
        }        

        if (_selectBorder != null)
        {
            _selectBorder.gameObject.SetActive(false);
        }        
    }

    protected void SetImageAndName(BaseItemDataSO itemData)
    {
        _itemImage.sprite = itemData.ItemIcon;
        _itemName.text = itemData.ItemName;
        _nameBackGround.SetActive(true);
    }

    protected void SetAmount(int amount)
    {
        _itemAmount.text = amount > 1 ? amount.ToString() : null;
        _countBackGround.SetActive(amount > 1);
        _remainingUse.gameObject.SetActive(false);
    }

    protected void SetRemainingUse(float remainingUse, float maxUse)
    {
        _remainingUse.gameObject.SetActive(true);
        _countBackGround.SetActive(false);

        float width = _remainingUse.rectTransform.rect.width;
        float ratio = Mathf.Clamp01(remainingUse / maxUse);
        float padding = width * (1f - ratio);

        _remainingUse.padding = new Vector4(0, 0, padding, 0);
    }

    protected void ClearBaseSlot()
    {
        StopPunchAnim();
        _itemImage.sprite = null;
        _itemName.text = null;
        _itemAmount.text = null;
        _nameBackGround.SetActive(false);
        _countBackGround.SetActive(false);
        _remainingUse.gameObject.SetActive(false);
        _remainingUse.padding = Vector4.zero;
        HideItem();
    }

    protected virtual void OnQuickMoveItem() { }

    protected void NotifyDragEnded()
    {
        if (!_isDragging) return;

        _isDragging = false;
        OnDragEnded?.Invoke();
    }

    #region 외부 호출 함수
    public void QuickMove()
    {
        OnQuickMoveItem();
    }

    public virtual void SetIndex(int index)
    {
        _slotIndex = index;
    }

    public virtual void SetSlot(ItemInstance itemInstance)
    {
        SetImageAndName(itemInstance.ItemData);

        if (itemInstance.ItemData is ConsumableItemDataSO consumable && consumable.ReusableCount > 0)
        {
            SetRemainingUse(itemInstance.RemainingUse, consumable.ReusableCount);
        }

        else
        {
            SetAmount(itemInstance.Amount);
        }

        ShowItem();
    }

    public void PlayPunchAnim()
    {
        if (!_useEffect)
        {
            return;
        }

        if (_itemImage == null)
        {
            return;
        }

        StopPunchAnim();

        _punchTween = _itemImage.rectTransform.DOPunchScale(new Vector3(_punchValue, _punchValue, _punchValue), _punchDuration, _vibrato, _elasticity);
    }

    public void SetSlotCollection(ISlotCollection collection)
    {
        _slotCollection = collection;
    }

    public virtual void SetSelectBorder(bool isActive)
    {
        if (_selectBorder == null)
        {
            return;
        }

        _selectBorder.gameObject.SetActive(isActive);
    }
    #endregion

    #region UI 이벤트 함수
    public virtual void OnPointerClick(PointerEventData eventData)
    {
        if (!_canMouseInteract)
        {
            return;
        }

        if (eventData.button == PointerEventData.InputButton.Left)
        {
            PlayPunchAnim();
            IngameUIManager.Instance.ShowItemInfo(this);
        }

        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            PlayPunchAnim();
            IngameUIManager.Instance.ShowItemContextMenu(this);
        }
    }

    public virtual void OnBeginDrag(PointerEventData eventData)
    {
        if (!_canMouseInteract)
        {
            return;
        }

        if (eventData.button != PointerEventData.InputButton.Left)
        {
            return;
        }

        if (_cloneParents == null)
        {
            return;
        }

        if (!_useClone)
        {
            return;
        }

        if (_slotCollection == null)
        {
            return;
        }

        ItemInstance item = _slotCollection.GetItem(_slotIndex);

        if (item == null)
        {
            return;
        }

        _dragClone = Instantiate(this.gameObject, _cloneParents);

        UI_SlotBase clone = _dragClone.GetComponent<UI_SlotBase>();

        if (clone != null)
        {
            clone.SetDragCloneVisual();
        }

        Image image = _dragClone.GetComponent<Image>();

        if (image != null)
        {
            image.enabled = false;
        }

        CanvasGroup canvasGroup = _dragClone.GetComponent<CanvasGroup>();

        if (canvasGroup != null)
        {
            canvasGroup.blocksRaycasts = false;
            canvasGroup.interactable = false;
            canvasGroup.alpha = _cloneAlphaValue;
        }

        _isDragging = true;
        OnDragStarted?.Invoke(this, item);
    }

    public virtual void OnDrag(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left)
        {
            return;
        }

        if (_dragClone == null)
        {
            return;
        }

        _dragClone.transform.position = eventData.position;
    }

    public virtual void OnEndDrag(PointerEventData eventData)
    {
        NotifyDragEnded();

        if (eventData.button != PointerEventData.InputButton.Left)
        {
            return;
        }

        if (_dragClone != null)
        {
            Destroy(_dragClone);
            _dragClone = null;
        }
    }

    public virtual void OnDrop(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left)
        {
            return;
        }

        if (eventData.pointerDrag == null)
        {
            return;
        }

        UI_SlotBase sourceSlot = eventData.pointerDrag.GetComponent<UI_SlotBase>();

        if (sourceSlot == null)
        {
            return;
        }

        if (!sourceSlot._canMouseInteract)
        {
            return;
        }

        if (ItemTransferHandler.Instance != null)
        {
            ItemInstance sourceItem = sourceSlot.SlotCollection.GetItem(sourceSlot.SlotIndex);

            if (sourceItem == null)
            {
                return;
            }

            ItemInstance targetItem = SlotCollection.GetItem(SlotIndex);

            bool isCtrlPressed = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);

            if (isCtrlPressed && targetItem == null && sourceItem != null && sourceItem.Amount >= 2)
            {
                ItemTransferHandler.Instance.StartSplit(sourceSlot.SlotCollection, sourceSlot.SlotIndex, SlotCollection, SlotIndex, sourceItem);
                return;
            }

            ItemTransferHandler.Instance.MoveItem(sourceSlot.SlotCollection, sourceSlot.SlotIndex, SlotCollection, SlotIndex);
        }
    }

    public virtual void OnPointerEnter(PointerEventData eventData)
    {
        HoveredSlot = this;

        if (_blurImage != null)
        {
            _blurImage.color = new Color32(120, 120, 120, 255);
            _blurImage.material = null;
        }

        IngameUIManager.Instance.ShowHoverKeyGuide(this);
    }

    public virtual void OnPointerExit(PointerEventData eventData)
    {
        if (HoveredSlot == this)
        {
            HoveredSlot = null;
        }

        if (_blurImage != null)
        {
            _blurImage.color = _originColor;
            _blurImage.material = _originMat;
        }

        IngameUIManager.Instance.HideHoverKeyGuide();
    }
    #endregion
}
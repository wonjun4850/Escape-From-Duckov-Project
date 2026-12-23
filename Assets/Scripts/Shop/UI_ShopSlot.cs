using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class UI_ShopSlot : UI_SlotBase
{
    #region 인스펙터
    [Header("가격 텍스트")]
    [SerializeField] private TextMeshProUGUI _priceText;

    [Header("품절 슬롯 색상")]
    [SerializeField] private Color _soldOutColor = new Color32(100, 100, 100, 255);
    #endregion

    #region 내부 변수
    private ShopItemInstance _shopItem;
    #endregion

    #region 프로퍼티
    public ShopItemInstance ShopItem => _shopItem;
    #endregion

    protected override void OnDisable()
    {
        base.OnDisable();

        if (_shopItem != null)
        {
            _shopItem.OnStockChanged -= StockChanged;
        }
    }

    private void StockChanged()
    {
        SetSoldOutColor(_shopItem.IsSoldOut());
    }

    private void SetPriceText(int totalPrice)
    {
        if (_priceText == null)
        {
            return;
        }

        _priceText.text = totalPrice.ToString("N0");
    }

    private void SetSoldOutColor(bool isSoldOut)
    {
        if (_blurImage == null)
        {
            return;
        }

        _blurImage.color = isSoldOut ? _soldOutColor : _originColor;
    }

    #region 외부 호출 함수
    public void SetSlot(ShopItemInstance shopItem)
    {
        if (_shopItem != null)
        {
            _shopItem.OnStockChanged -= StockChanged;
        }

        _shopItem = shopItem;

        if (_shopItem == null)
        {
            return;
        }

        _shopItem.OnStockChanged += StockChanged;

        SetImageAndName(shopItem.ItemData);

        if (shopItem.ItemData is ConsumableItemDataSO consumable && consumable.ReusableCount > 0)
        {
            SetRemainingUse(consumable.ReusableCount, consumable.ReusableCount);
        }

        else
        {
            SetAmount(shopItem.BundleAmount);
        }

        SetPriceText(shopItem.TotalPrice);
        SetSoldOutColor(shopItem.IsSoldOut());
        ShowItem();
    }
    #endregion

    #region UI 이벤트 함수
    public override void OnPointerClick(PointerEventData eventData)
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
    }

    public override void OnPointerEnter(PointerEventData eventData)
    {
        // 호버 연출 차단
    }

    public override void OnPointerExit(PointerEventData eventData)
    {
        // 호버 연출 차단
    }
    #endregion
}

using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class UI_ShopSlot : UI_SlotBase
{
	#region 인스펙터
	[Header("가격 텍스트")]
	[SerializeField] private TextMeshProUGUI _priceText;
    #endregion

    #region 내부 변수
    private ShopItemInstance _shopItem;
    #endregion

    #region 프로퍼티
    public ShopItemInstance ShopItem => _shopItem;
    #endregion

    private void SetPriceText(int totalPrice)
    {
        if (_priceText == null)
        {
            return;
        }

        _priceText.text = totalPrice.ToString("N0");
    }

    #region 외부 호출 함수
    public void SetSlot(ShopItemInstance shopItem)
    {
        _shopItem = shopItem;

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
        if (_blurImage != null)
        {
            _blurImage.color = new Color32(120, 120, 120, 255);
            _blurImage.material = null;
        }
    }

    public override void OnPointerExit(PointerEventData eventData)
    {
        if (_blurImage != null)
        {
            _blurImage.color = _originColor;
            _blurImage.material = _originMat;
        }
    }
    #endregion
}

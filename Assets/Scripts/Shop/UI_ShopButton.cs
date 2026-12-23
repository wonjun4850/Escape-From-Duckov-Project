using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_ShopButton : MonoBehaviour
{
    #region 인스펙터
    [Header("아이템 정보 패널 참조")]
    [SerializeField] private UI_ItemInfoPanel _itemInfoPanel;

    [Header("상점 매니저 참조")]
    [SerializeField] private ShopManager _shopManager;

    [Header("상점 메세지 참조")]
    [SerializeField] private UI_ShopMessage _shopMessage;

    [Header("버튼 참조")]
    [SerializeField] private Image _buttonImage;
    [SerializeField] private TextMeshProUGUI _buttonText;

    [Header("버튼 색상")]
    [SerializeField] private Color _buyColor = Color.white;
    [SerializeField] private Color _sellColor = Color.white;
    [SerializeField] private Color _soldOutColor = Color.gray;
    #endregion

    private void SetButton(string text, Color color)
    {
        _buttonText.text = text;
        _buttonImage.color = color;
    }

    #region 외부 호출 함수
    public void SetBuyButton()
    {
        SetButton("구매", _buyColor);
    }

    public void SetSellButton()
    {
        SetButton("판매", _sellColor);
    }

    public void SetSoldOutButton()
    {
        SetButton("품절", _soldOutColor);
    }
    #endregion

    #region 버튼 함수
    public void OnClickTradeButton()
    {
        UI_SlotBase slot = _itemInfoPanel.CurrentSlot;

        if (slot == null)
        {
            return;
        }

        string itemName;
        bool success;

        if (slot is UI_ShopSlot shopSlot)
        {
            itemName = shopSlot.ShopItem.ItemData.ItemName;
            success = _shopManager.TryBuyItem(shopSlot.ShopItem);

            if (success)
            {
                _shopMessage.ShowBuyComplete(itemName);
            }
        }

        else
        {
            ItemInstance item = slot.SlotCollection.GetItem(slot.SlotIndex);

            if (item == null)
            {
                return;
            }

            itemName = item.ItemData.ItemName;
            success = _shopManager.TrySellItem(slot.SlotCollection, slot.SlotIndex);

            if (success)
            {
                _shopMessage.ShowSellComplete(itemName);
                _itemInfoPanel.Hide();
            }
        }
    }
    #endregion
}
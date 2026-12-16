using UnityEngine;

public class UI_ItemContextMenu : MonoBehaviour
{
    #region 인스펙터
    [SerializeField] private GameObject _useButton;
    [SerializeField] private GameObject _equipButton;
    [SerializeField] private GameObject _unequipButton;
    [SerializeField] private GameObject _splitButton;

    [Header("위치 보정값")]
    [SerializeField] private Vector3 _positionOffset;
    #endregion

    #region 내부 변수
    private ItemInstance _currentItem;
    private Player _player;
    private ISlotCollection _currentSlotCollection;
    private int _currentSlotIndex;
    #endregion

    private void OnDisable()
    {
        _currentItem = null;
        _currentSlotCollection = null;
        _currentSlotIndex = -1;
    }

    private void SetButton()
    {
        if (_currentItem == null)
        {
            return;
        }

        bool isEquipped = _player.EquipmentHandler.IsEquippedSlot(_currentSlotCollection);

        _useButton.SetActive(_currentItem.ItemData is ConsumableItemDataSO);
        _equipButton.SetActive(!isEquipped && _currentItem.ItemData is EquipmentItemDataSO);
        _unequipButton.SetActive(isEquipped && _currentItem.ItemData is EquipmentItemDataSO);
        _splitButton.SetActive(_currentItem.Amount > 1);
    }

    #region 외부 호출 함수
    public void Show(UI_SlotBase slot)
    {
        if (slot == null)
        {
            Hide();
            return;
        }

        ItemInstance item = slot.SlotCollection.GetItem(slot.SlotIndex);

        if (item == null)
        {
            Hide();
            return;
        }

        if (_currentItem == item)
        {
            Hide();
            return;
        }

        _currentItem = item;
        _currentSlotCollection = slot.SlotCollection;
        _currentSlotIndex = slot.SlotIndex;
        SetButton();

        bool isLeftSide = slot.transform.position.x < Screen.width * 0.5f;

        if (isLeftSide)
        {
            transform.position = slot.transform.position + _positionOffset;
        }

        else
        {
            transform.position = slot.transform.position + new Vector3(-_positionOffset.x * 3.5f, _positionOffset.y, 0f);
        }

        this.gameObject.SetActive(true);
    }

    public void Hide()
    {
        _currentItem = null;
        _currentSlotCollection = null;
        _currentSlotIndex = -1;

        this.gameObject.SetActive(false);
    }

    public void SetPlayer(Player player)
    {
        if (player == null)
        {
            Debug.LogWarning("_player = null");
            return;
        }

        _player = player;
    }
    #endregion

    #region 버튼 함수
    public void OnClickUseButton()
    {
        if (_currentSlotCollection == null)
        {
            return;
        }

        _player.ItemUseHandler.TryUse(_currentSlotCollection, _currentSlotIndex);
        Hide();
    }

    public void OnClickEquipButton()
    {
        if (_currentSlotCollection == null)
        {
            return;
        }

        _player.EquipmentHandler.TryEquip(_currentSlotCollection, _currentSlotIndex);
        Hide();
    }

    public void OnClickUnequipButton()
    {
        if (_currentSlotCollection == null)
        {
            return;
        }

        _player.EquipmentHandler.TryUnequip(_currentSlotIndex);
        Hide();
    }

    public void OnClickSplitButton()
    {
        if (_currentItem == null || _currentSlotCollection == null)
        {
            return;
        }

        ItemTransferHandler.Instance.StartSplit(_currentSlotCollection, _currentSlotIndex, _currentItem);
        Hide();
    }

    public void OnClickDropButton()
    {
        if (_currentSlotCollection == null)
        {
            return;
        }

        ItemTransferHandler.Instance.DropItem(_currentSlotCollection, _currentSlotIndex);
        Hide();
    }
    #endregion
}
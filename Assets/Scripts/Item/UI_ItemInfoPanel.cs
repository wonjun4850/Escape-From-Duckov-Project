using DG.Tweening;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_ItemInfoPanel : MonoBehaviour
{
    public enum EItemTag
    {
        None,
        Weapon,
        Head,
        Body,
        Bag,
        Totem,
        Ammo,
        Food,
        Medicine,
        Material,
        Special,
        GPU,
    }

    public enum EWeaponOptionType
    {
        None,
        Type,
        Damage,
        EffectiveRange,
        DmgOutside,
        FireRate,
        MagazineSize,
        ReloadTime,
        RecoilX,
        RecoilY,
        Spread,
        HeadshotMultiplier,
        MoveSpeed,
        ProjectileSpeed,
    }

    public enum ENonWeaponOptionType
    {
        None,
        MaxWeight,
        BagSpace,
        Defense,
        MaxHp,
    }

    [System.Serializable]
    public struct TagBundle
    {
        public EItemTag Tag;
        public GameObject TagObject;
    }

    [System.Serializable]
    public struct WeaponOptionBundle
    {
        public EWeaponOptionType OptionType;
        public TextMeshProUGUI ValueText;
    }

    [System.Serializable]
    public struct NonWeaponOptionBundle
    {
        public ENonWeaponOptionType OptionType;
        public GameObject OptionObject;
        public TextMeshProUGUI ValueText;
    }

    #region 인스펙터
    [Header("버튼 참조")]
    [SerializeField] private UI_ShopButton _shopButton;

    [Header("상점 재고 표시")]
    [SerializeField] private TextMeshProUGUI _stockText;

    [Header("스크롤 라인 참조")]
    [SerializeField] private ItemInfoScrollLineController _scrollLineController;

    [Header("캔버스 그룹")]
    [SerializeField] private CanvasGroup _canvasGroup;

    [Header("연출 설정")]
    [SerializeField] private float _duration = 0.2f;

    [Header("고정 영역 (Fixed Area)")]
    [SerializeField] private TextMeshProUGUI _itemNameText;
    [SerializeField] private TextMeshProUGUI _weightText;

    [SerializeField] private GameObject _useableTag;

    [SerializeField] private GameObject _remainingObj;
    [SerializeField] private TextMeshProUGUI _remainingText;
    [SerializeField] private RectMask2D _remainingUseMask;

    [SerializeField] private GameObject _amountObj;
    [SerializeField] private TextMeshProUGUI _amountText;

    [SerializeField] private TextMeshProUGUI _descriptionText;

    [SerializeField] private Image _itemImage;

    [Header("태그 연결")]
    [SerializeField] private List<TagBundle> _tagList = new List<TagBundle>();


    [Space(16)]
    [Header("가변 영역 (Variable Area)")]
    [SerializeField] private GameObject _variableEquipment;
    [Header("무기 장비")]
    [SerializeField] private GameObject _weaponTypeObj;
    [SerializeField] private List<WeaponOptionBundle> _weaponList = new List<WeaponOptionBundle>();
    [Header("비무기 장비")]
    [SerializeField] private GameObject _nonWeaponTypeObj;
    [SerializeField] private List<NonWeaponOptionBundle> _nonWeaponList = new List<NonWeaponOptionBundle>();

    [Header("소모품")]
    [SerializeField] private GameObject _variableConsumable;
    [SerializeField] private TextMeshProUGUI _hpRestoreText;
    [SerializeField] private TextMeshProUGUI _energyRestoreText;
    [SerializeField] private TextMeshProUGUI _hydrationRestoreText;
    #endregion

    #region 내부 변수
    private UI_SlotBase _currentSlot;
    private Dictionary<EItemTag, GameObject> _tagDictionary = new Dictionary<EItemTag, GameObject>();
    private HashSet<EItemTag> _tagSet = new HashSet<EItemTag>();
    private Dictionary<EWeaponOptionType, TextMeshProUGUI> _weaponDictonary = new Dictionary<EWeaponOptionType, TextMeshProUGUI>();
    private Dictionary<ENonWeaponOptionType, NonWeaponOptionBundle> _nonWeaponDictonary = new Dictionary<ENonWeaponOptionType, NonWeaponOptionBundle>();
    private bool _onlyOnce = false;
    private bool _isShopMode;
    private ShopItemInstance _currentShopItem;
    #endregion

    #region 프로퍼티
    public bool IsShopMode => _isShopMode;
    public UI_SlotBase CurrentSlot => _currentSlot;
    #endregion

    private void OnDisable()
    {
        _canvasGroup.DOKill();
        _canvasGroup.alpha = 0f;
    }

    private void Init()
    {
        _tagDictionary.Clear();

        foreach (var tag in _tagList)
        {
            if (tag.TagObject == null)
            {
                continue;
            }

            if (!_tagDictionary.ContainsKey(tag.Tag))
            {
                _tagDictionary.Add(tag.Tag, tag.TagObject);
            }
        }

        _weaponDictonary.Clear();

        foreach (var weapon in _weaponList)
        {
            if (weapon.OptionType == EWeaponOptionType.None || weapon.ValueText == null)
            {
                continue;
            }

            _weaponDictonary.Add(weapon.OptionType, weapon.ValueText);
        }

        _nonWeaponDictonary.Clear();

        foreach (var nonWeapon in _nonWeaponList)
        {
            if (nonWeapon.OptionType == ENonWeaponOptionType.None)
            {
                continue;
            }

            _nonWeaponDictonary.Add(nonWeapon.OptionType, nonWeapon);
        }

        _onlyOnce = true;
    }

    private void Appear()
    {
        if (_canvasGroup == null)
        {
            return;
        }

        _canvasGroup.DOKill();
        this.gameObject.SetActive(true);
        _canvasGroup.DOFade(1f, _duration).OnComplete(() =>
        {
            if (_scrollLineController != null)
            {
                _scrollLineController.SetActiveScrollLine(true);
            }
        });
    }

    private void Disappear()
    {
        if (_canvasGroup == null)
        {
            return;
        }

        _canvasGroup.DOKill();

        if (_scrollLineController != null)
        {
            _scrollLineController.SetActiveScrollLine(false);
        }

        _canvasGroup.DOFade(0f, _duration).OnComplete(() => this.gameObject.SetActive(false));
    }

    private void SetFixedArea(BaseItemDataSO baseItem, float totalWeight, int amount, float remainingUse)
    {
        if (baseItem == null)
        {
            return;
        }

        _itemNameText.text = baseItem.ItemName;
        _weightText.text = $"{totalWeight:0.#} kg";

        _useableTag.SetActive(false);
        _remainingObj.SetActive(false);
        _amountObj.SetActive(false);

        if (baseItem is ConsumableItemDataSO consumable)
        {
            _useableTag.SetActive(true);

            if (consumable.ReusableCount > 0)
            {
                _remainingText.text = $"{remainingUse} / {consumable.ReusableCount}";
                _remainingObj.SetActive(true);
                SetRemainingUse(remainingUse, consumable.ReusableCount);
            }
        }

        if (baseItem.MaxStackSize > 1)
        {
            _amountText.text = amount.ToString();
            _amountObj.SetActive(true);
        }

        _itemImage.sprite = baseItem.ItemIcon;
        _descriptionText.text = baseItem.ItemDescription;

        ApplyTag(baseItem);
    }

    private void SetRemainingUse(float remainingUse, float maxUse)
    {
        float width = _remainingUseMask.rectTransform.rect.width;
        float ratio = Mathf.Clamp01(remainingUse / maxUse);
        float padding = width * (1f - ratio);

        _remainingUseMask.padding = new Vector4(0, 0, padding, 0);
    }

    private void CollectTag(BaseItemDataSO baseItem)
    {
        if (baseItem == null)
        {
            return;
        }

        _tagSet.Clear();

        if (baseItem is EquipmentItemDataSO equipmentItem)
        {
            switch (equipmentItem.EquipmentSlot)
            {
                case EquipmentItemDataSO.EEquipmentSlot.Weapon:
                case EquipmentItemDataSO.EEquipmentSlot.MeleeWeapon:
                    _tagSet.Add(EItemTag.Weapon);
                    break;

                case EquipmentItemDataSO.EEquipmentSlot.Head:
                    _tagSet.Add(EItemTag.Head);
                    break;

                case EquipmentItemDataSO.EEquipmentSlot.Body:
                    _tagSet.Add(EItemTag.Body);
                    break;

                case EquipmentItemDataSO.EEquipmentSlot.Backpack:
                    _tagSet.Add(EItemTag.Bag);
                    break;

                case EquipmentItemDataSO.EEquipmentSlot.Totem:
                    _tagSet.Add(EItemTag.Totem);
                    break;
            }
        }

        if (baseItem is ConsumableItemDataSO consumableItem)
        {
            switch (consumableItem.ConsumableType)
            {
                case ConsumableItemDataSO.EConsumableType.Recovery:
                    _tagSet.Add(EItemTag.Medicine);
                    break;
                case ConsumableItemDataSO.EConsumableType.Food:
                    _tagSet.Add(EItemTag.Food);
                    break;
            }
        }

        switch (baseItem.ItemType)
        {
            case BaseItemDataSO.EType.Material:
                _tagSet.Add(EItemTag.Material);
                break;

            case BaseItemDataSO.EType.Ammo:
                _tagSet.Add(EItemTag.Ammo);
                break;
        }

        if (baseItem.ItemId == "m_farming8")
        {
            _tagSet.Add(EItemTag.GPU);
        }

        if (baseItem.ItemId == "m_corpse1" || baseItem.ItemId == "m_cash")
        {
            _tagSet.Add(EItemTag.Special);
        }
    }

    private void ApplyTag(BaseItemDataSO baseItem)
    {
        CollectTag(baseItem);

        foreach (var tag in _tagDictionary)
        {
            if (tag.Value == null)
            {
                continue;
            }

            tag.Value.SetActive(_tagSet.Contains(tag.Key));
        }
    }

    private void SetVariableArea(BaseItemDataSO baseItem)
    {
        if (baseItem == null)
        {
            return;
        }

        _variableEquipment.SetActive(false);
        _variableConsumable.SetActive(false);
        _weaponTypeObj.SetActive(false);
        _nonWeaponTypeObj.SetActive(false);

        if (baseItem is WeaponItemDataSO weapon)
        {
            UpdateWeaponOptionText(weapon);
            _weaponTypeObj.SetActive(true);
            _variableEquipment.SetActive(true);
        }

        else if (baseItem is EquipmentItemDataSO equipment)
        {
            UpdateNonWeaponOptionText(equipment);
            _nonWeaponTypeObj.SetActive(true);
            _variableEquipment.SetActive(true);
        }

        else if (baseItem is ConsumableItemDataSO consumable)
        {
            _hpRestoreText.gameObject.SetActive(false);
            _energyRestoreText.gameObject.SetActive(false);
            _hydrationRestoreText.gameObject.SetActive(false);

            if (consumable.HealthRestore > 0)
            {
                _hpRestoreText.text = $"· 생명력 회복 : {consumable.HealthRestore}";

                if (consumable.ReusableCount > 0)
                {
                    _hpRestoreText.text += " (소모 : 1)";
                }

                _hpRestoreText.gameObject.SetActive(true);
            }

            if (consumable.EnergyRestore > 0)
            {
                _energyRestoreText.text = $"· 에너지 : {consumable.EnergyRestore}";
                _energyRestoreText.gameObject.SetActive(true);
            }

            if (consumable.HydrationRestore > 0)
            {
                _hydrationRestoreText.text = $"· 수분 : {consumable.HydrationRestore}";
                _hydrationRestoreText.gameObject.SetActive(true);
            }

            _variableConsumable.SetActive(true);
        }
    }

    private void SetWeaponValue(EWeaponOptionType type, string valueText)
    {
        if (_weaponDictonary.TryGetValue(type, out var weaponValue))
        {
            weaponValue.text = valueText.ToString();
        }
    }

    private void SetWeaponValue(EWeaponOptionType type, float value)
    {
        SetWeaponValue(type, value.ToString());
    }

    private void SetWeaponValue(EWeaponOptionType type, int value)
    {
        SetWeaponValue(type, value.ToString());
    }

    private void UpdateWeaponOptionText(WeaponItemDataSO weaponItem)
    {
        if (weaponItem == null)
        {
            return;
        }

        switch (weaponItem.WeaponType)
        {
            case WeaponItemDataSO.EWeaponType.Pistol:
            case WeaponItemDataSO.EWeaponType.SMG:
                SetWeaponValue(EWeaponOptionType.Type, "S");
                break;

            case WeaponItemDataSO.EWeaponType.Rifle:
                SetWeaponValue(EWeaponOptionType.Type, "AR");
                break;

            case WeaponItemDataSO.EWeaponType.Shotgun:
                SetWeaponValue(EWeaponOptionType.Type, "산탄");
                break;

            case WeaponItemDataSO.EWeaponType.BattleRifle:
                SetWeaponValue(EWeaponOptionType.Type, "L");
                break;
        }

        SetWeaponValue(EWeaponOptionType.Damage, weaponItem.Damage);
        SetWeaponValue(EWeaponOptionType.EffectiveRange, weaponItem.EffectiveRange);
        SetWeaponValue(EWeaponOptionType.DmgOutside, weaponItem.DamageOutsideEffectiveRange);
        SetWeaponValue(EWeaponOptionType.FireRate, weaponItem.FireRate);
        SetWeaponValue(EWeaponOptionType.MagazineSize, weaponItem.MagazineSize);
        SetWeaponValue(EWeaponOptionType.ReloadTime, weaponItem.ReloadTime);
        SetWeaponValue(EWeaponOptionType.RecoilX, weaponItem.RecoilX);
        SetWeaponValue(EWeaponOptionType.RecoilY, weaponItem.RecoilY);
        SetWeaponValue(EWeaponOptionType.Spread, weaponItem.Spread);
        SetWeaponValue(EWeaponOptionType.HeadshotMultiplier, weaponItem.HeadshotMultiplier);
        SetWeaponValue(EWeaponOptionType.MoveSpeed, weaponItem.MoveSpeedModifier);
        SetWeaponValue(EWeaponOptionType.ProjectileSpeed, weaponItem.ProjectileSpeed);
    }

    private void UpdateNonWeaponOptionText(EquipmentItemDataSO equipmentItem)
    {
        foreach (var nonWeapon in _nonWeaponDictonary)
        {
            if (nonWeapon.Value.OptionObject != null)
            {
                nonWeapon.Value.OptionObject.SetActive(false);
            }
        }

        if (equipmentItem == null)
        {
            return;
        }

        if (equipmentItem is ArmorItemDataSO armor)
        {
            if (armor.ArmorValue > 0)
            {
                SetNonWeaponOption(ENonWeaponOptionType.Defense, $"+{armor.ArmorValue}");
            }

            if (armor.ExtraCarryWeight > 0)
            {
                SetNonWeaponOption(ENonWeaponOptionType.MaxWeight, $"+{armor.ExtraCarryWeight}");
            }

            if (armor.ExtraInventorySlots > 0)
            {
                SetNonWeaponOption(ENonWeaponOptionType.BagSpace, $"+{armor.ExtraInventorySlots}");
            }
        }

        else if (equipmentItem is TotemItemDataSO totem && totem.BonusValue > 0)
        {
            switch (totem.TotemType)
            {
                case TotemItemDataSO.ETotemType.Defense:
                    SetNonWeaponOption(ENonWeaponOptionType.Defense, $"+{totem.BonusValue}");
                    break;

                case TotemItemDataSO.ETotemType.Health:
                    SetNonWeaponOption(ENonWeaponOptionType.MaxHp, $"+{totem.BonusValue}");
                    break;

                case TotemItemDataSO.ETotemType.CarryWeight:
                    SetNonWeaponOption(ENonWeaponOptionType.MaxWeight, $"+{totem.BonusValue}");
                    break;

                case TotemItemDataSO.ETotemType.InventorySlot:
                    SetNonWeaponOption(ENonWeaponOptionType.BagSpace, $"+{totem.BonusValue}");
                    break;
            }
        }
    }

    private void SetNonWeaponOption(ENonWeaponOptionType type, string valueText)
    {
        if (!_nonWeaponDictonary.TryGetValue(type, out var bundle))
        {
            return;
        }

        if (bundle.ValueText != null)
        {
            bundle.ValueText.text = valueText;
        }

        if (bundle.OptionObject != null)
        {
            bundle.OptionObject.SetActive(true);
        }
    }

    private void ShowItemInfo(BaseItemDataSO baseItem, float totalWeight, int amount, float remainingUse)
    {
        if (baseItem == null)
        {
            return;
        }

        SetFixedArea(baseItem, totalWeight, amount, remainingUse);
        SetVariableArea(baseItem);
        Appear();
    }

    private void SubscribeStock(ShopItemInstance shopItem)
    {
        UnsubscribeStock();

        if (shopItem == null)
        {
            return;
        }

        _currentShopItem = shopItem;
        _currentShopItem.OnStockChanged += RefreshStock;
        RefreshStock();
    }

    private void UnsubscribeStock()
    {
        if (_currentShopItem == null)
        {
            return;
        }

        _currentShopItem.OnStockChanged -= RefreshStock;
        _currentShopItem = null;
    }

    private void RefreshStock()
    {
        if (_currentShopItem == null || _stockText == null)
        {
            return;
        }

        _stockText.text = $"재고 : {_currentShopItem.CurrentStock} / {_currentShopItem.InitStock}";
    }

    #region 외부 호출 함수
    public void Show(UI_SlotBase slot)
    {
        if (!_onlyOnce)
        {
            Init();
        }

        if (slot == null)
        {
            Hide();
            return;
        }

        UnsubscribeStock();
        _stockText.gameObject.SetActive(false);
        ItemInstance item = slot.SlotCollection.GetItem(slot.SlotIndex);

        if (item == null)
        {
            Hide();
            return;
        }

        if (_currentSlot == slot)
        {
            Hide();
            return;
        }

        if (_currentSlot != null)
        {
            _currentSlot.SetSelectBorder(false);
        }

        _currentSlot = slot;
        _currentSlot.SetSelectBorder(true);

        if (_isShopMode)
        {
            _shopButton.gameObject.SetActive(true);
            _shopButton.SetSellButton();
        }
        else
        {
            _shopButton.gameObject.SetActive(false);
        }

        ShowItemInfo(item.ItemData, item.TotalWeight, item.Amount, item.RemainingUse);
    }

    public void Show(UI_ShopSlot slot)
    {
        if (!_onlyOnce)
        {
            Init();
        }

        if (slot == null)
        {
            Hide();
            return;
        }

        ShopItemInstance item = slot.ShopItem;

        if (_currentSlot == slot)
        {
            Hide();
            return;
        }

        if (_currentSlot != null)
        {
            _currentSlot.SetSelectBorder(false);
        }

        _currentSlot = slot;
        _currentSlot.SetSelectBorder(true);
        _stockText.gameObject.SetActive(true);
        SubscribeStock(item);

        if (_isShopMode)
        {
            _shopButton.gameObject.SetActive(true);

            if (item.IsSoldOut())
            {
                _shopButton.SetSoldOutButton();
            }
            else
            {
                _shopButton.SetBuyButton();
            }
        }
        else
        {
            _shopButton.gameObject.SetActive(false);
        }

        ShowItemInfo(item.ItemData, item.TotalWeight, item.BundleAmount, item.MaxUse);
    }

    public void Hide()
    {
        UnsubscribeStock();

        if (!gameObject.activeSelf)
        {
            return;
        }

        if (_currentSlot != null)
        {
            _currentSlot.SetSelectBorder(false);
            _currentSlot = null;
        }

        _stockText.gameObject.SetActive(false);
        Disappear();
    }

    public void SetShopMode(bool isShopMode)
    {
        _isShopMode = isShopMode;
    }
    #endregion
}
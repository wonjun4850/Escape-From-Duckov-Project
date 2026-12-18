using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class QuickSlotManager : MonoBehaviour
{
    #region 내부 변수
    public static QuickSlotManager Instance { get; private set; }
    private QuickSlot[] _quickSlots = new QuickSlot[6];
    private Player _player;
    public event System.Action<int> OnQuickSlotChanged;
    private bool _isInit = false;
    private int _holdWeaponIndex = -1;
    private int _highlightIndex = -1;
    public event System.Action OnHighlightSlotChanged;
    public event System.Action<int> OnHoldWeaponChanged;
    public const int WEAPON_SLOT_COUNT = 2;
    #endregion

    #region 프로퍼티
    public QuickSlot[] QuickSlots => _quickSlots;
    public bool IsInit => _isInit;
    public int HoldWeaponIndex => _holdWeaponIndex;
    public int HighlightIndex => _highlightIndex;
    public Player Player => _player;
    #endregion

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += OnSceneLoaded;

        for (int i = 0; i < _quickSlots.Length; i++)
        {
            _quickSlots[i] = new QuickSlot();
        }

        _isInit = true;
    }

    private void OnEnable()
    {
        if (ItemTransferHandler.Instance != null)
        {
            ItemTransferHandler.Instance.OnItemTransferCompleted += ItemTransferCompleted;
        }
    }

    private void Start()
    {
        // Ingame 키맵
        InputCommandHub.Instance.RegisterCommands("Player.MeleeSlot", new SimpleCommand(Unarm));
        InputCommandHub.Instance.RegisterCommands("Player.WeaponSlot1", new SimpleCommand(WeaponSlot1));
        InputCommandHub.Instance.RegisterCommands("Player.WeaponSlot2", new SimpleCommand(WeaponSlot2));
        InputCommandHub.Instance.RegisterCommands("Player.QuickSlot3", new SimpleCommand(UseQuickSlot3));
        InputCommandHub.Instance.RegisterCommands("Player.QuickSlot4", new SimpleCommand(UseQuickSlot4));
        InputCommandHub.Instance.RegisterCommands("Player.QuickSlot5", new SimpleCommand(UseQuickSlot5));
        InputCommandHub.Instance.RegisterCommands("Player.QuickSlot6", new SimpleCommand(UseQuickSlot6));
        InputCommandHub.Instance.RegisterCommands("Player.QuickSlot7", new SimpleCommand(UseQuickSlot7));
        InputCommandHub.Instance.RegisterCommands("Player.QuickSlot8", new SimpleCommand(UseQuickSlot8));

        // UI 키맵
        InputCommandHub.Instance.RegisterCommands("Ui.QuickSlotRegister3", new SimpleCommand(OnQuickSlotRegister3));
        InputCommandHub.Instance.RegisterCommands("Ui.QuickSlotRegister4", new SimpleCommand(OnQuickSlotRegister4));
        InputCommandHub.Instance.RegisterCommands("Ui.QuickSlotRegister5", new SimpleCommand(OnQuickSlotRegister5));
        InputCommandHub.Instance.RegisterCommands("Ui.QuickSlotRegister6", new SimpleCommand(OnQuickSlotRegister6));
        InputCommandHub.Instance.RegisterCommands("Ui.QuickSlotRegister7", new SimpleCommand(OnQuickSlotRegister7));
        InputCommandHub.Instance.RegisterCommands("Ui.QuickSlotRegister8", new SimpleCommand(OnQuickSlotRegister8));

    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }

        SceneManager.sceneLoaded -= OnSceneLoaded;

        if (ItemTransferHandler.Instance != null)
        {
            ItemTransferHandler.Instance.OnItemTransferCompleted -= ItemTransferCompleted;
        }

        if (_player != null && _player.ItemUseHandler != null)
        {
            _player.ItemUseHandler.OnCompleteUse -= CompleteUse;
        }

        if (_player != null && _player.PlayerTimeAction != null)
        {
            _player.PlayerTimeAction.OnActionEnded -= ActionEnded;
        }

        if (_player != null && _player.EquipmentSlot != null)
        {
            _player.EquipmentSlot.OnSlotChanged -= SlotChanged;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Lobby")
        {
            Destroy(gameObject);
            return;
        }
    }

    private void ActionEnded()
    {
        SetHighlightSlot(_holdWeaponIndex);
    }

    private void CompleteUse()
    {
        ItemTransferCompleted();
    }

    private void SlotChanged(int index)
    {
        if (index < 0 || index >= WEAPON_SLOT_COUNT)
        {
            return;
        }

        if (_holdWeaponIndex != index)
        {
            return;
        }

        if (_player.EquipmentSlot.HasWeaponInSlot(index))
        {
            return;
        }

        SetHoldWeapon(-1);
    }

    private void ItemTransferCompleted()
    {
        if (_player == null || _player.Inventory == null)
        {
            return;
        }

        for (int i = 0; i < _quickSlots.Length; i++)
        {
            ItemInstance item = _quickSlots[i].ItemInstance;

            if (item == null)
            {
                continue;
            }

            if (!ContainsItem(item))
            {
                _quickSlots[i].UnregisterItem();
            }

            OnQuickSlotChanged?.Invoke(i);
        }
    }

    private bool ContainsItem(ItemInstance item)
    {
        for (int i = 0; i < _player.Inventory.SlotCount; i++)
        {
            if (ReferenceEquals(_player.Inventory.GetItem(i), item))
            {
                return true;
            }
        }

        return false;
    }

    private void RegisterItem(int quickSlotIndex)
    {
        if (_player == null || _player.Inventory == null)
        {
            return;
        }

        UI_SlotBase slot = UI_SlotBase.HoveredSlot;

        if (slot == null)
        {
            return;
        }

        if (!ReferenceEquals(slot.SlotCollection, _player.Inventory))
        {
            return;
        }

        ItemInstance item = slot.SlotCollection.GetItem(slot.SlotIndex);

        if (item == null)
        {
            return;
        }

        if (item.ItemData is ConsumableItemDataSO)
        {
            QuickSlot quickSlot = _quickSlots[quickSlotIndex];

            if (quickSlot.IsSameItem(item))
            {
                quickSlot.UnregisterItem();
                OnQuickSlotChanged?.Invoke(quickSlotIndex);
                return;
            }

            for (int i = 0; i < _quickSlots.Length; i++)
            {
                if (_quickSlots[i].IsSameItem(item))
                {
                    _quickSlots[i].UnregisterItem();
                    OnQuickSlotChanged?.Invoke(i);
                }
            }

            quickSlot.RegisterItem(item);
            OnQuickSlotChanged?.Invoke(quickSlotIndex);
        }
    }

    private void UseQuickSlot(int quickSlotIndex)
    {
        ItemInstance item = _quickSlots[quickSlotIndex].ItemInstance;

        if (item == null)
        {
            return;
        }

        for (int i = 0; i < _player.Inventory.InventorySlots.Count; i++)
        {
            if (item != _player.Inventory.InventorySlots[i])
            {
                continue;
            }

            bool isUsed = _player.ItemUseHandler.TryUse(_player.Inventory, i);
            
            if (isUsed)
            {
                SetHighlightSlot(quickSlotIndex + WEAPON_SLOT_COUNT);
            }

            return;
        }
    }

    private void SetHighlightSlot(int hudIndex)
    {
        if (_highlightIndex == hudIndex)
        {
            return;
        }

        _highlightIndex = hudIndex;
        OnHighlightSlotChanged?.Invoke();
    }

    private void SetHoldWeapon(int weaponIndex)
    {
        if (weaponIndex >= 0)
        {
            if (_player == null || !_player.EquipmentSlot.HasWeaponInSlot(weaponIndex))
            {
                return;
            }
        }

        if (_holdWeaponIndex == weaponIndex)
        {
            return;
        }

        _holdWeaponIndex = weaponIndex;
        SetHighlightSlot(weaponIndex);
        OnHoldWeaponChanged?.Invoke(weaponIndex);
    }

    private void Unarm()
    {
        SetHoldWeapon(-1);
    }

    private void WeaponSlot1()
    {
        SetHoldWeapon(0);
    }

    private void WeaponSlot2()
    {
        SetHoldWeapon(1);
    }    

    #region 키 입력 처리
    private void UseQuickSlot3()
    {
        UseQuickSlot(0);
    }

    private void UseQuickSlot4()
    {
        UseQuickSlot(1);
    }

    private void UseQuickSlot5()
    {
        UseQuickSlot(2);
    }

    private void UseQuickSlot6()
    {
        UseQuickSlot(3);
    }

    private void UseQuickSlot7()
    {
        UseQuickSlot(4);
    }

    private void UseQuickSlot8()
    {
        UseQuickSlot(5);
    }

    private void OnQuickSlotRegister3()
    {
        RegisterItem(0);
    }

    private void OnQuickSlotRegister4()
    {
        RegisterItem(1);
    }

    private void OnQuickSlotRegister5()
    {
        RegisterItem(2);
    }

    private void OnQuickSlotRegister6()
    {
        RegisterItem(3);
    }

    private void OnQuickSlotRegister7()
    {
        RegisterItem(4);
    }

    private void OnQuickSlotRegister8()
    {
        RegisterItem(5);
    }
    #endregion

    #region 외부 호출 함수
    public void SetPlayer(Player player)
    {
        if (_player != null)
        {
            if (_player.ItemUseHandler != null)
            {
                _player.ItemUseHandler.OnCompleteUse -= CompleteUse;
            }

            if (_player.PlayerTimeAction != null)
            {
                _player.PlayerTimeAction.OnActionEnded -= ActionEnded;
            }

            if (_player.EquipmentSlot != null)
            {
                _player.EquipmentSlot.OnSlotChanged -= SlotChanged;
            }
        }

        _player = player;

        if (_player != null)
        {
            if (_player.ItemUseHandler != null)
            {
                _player.ItemUseHandler.OnCompleteUse += CompleteUse;
            }

            if (_player.PlayerTimeAction != null)
            {
                _player.PlayerTimeAction.OnActionEnded += ActionEnded;
            }

            if (_player.EquipmentSlot != null)
            {
                _player.EquipmentSlot.OnSlotChanged += SlotChanged;
            }
        }
    }
    #endregion
}

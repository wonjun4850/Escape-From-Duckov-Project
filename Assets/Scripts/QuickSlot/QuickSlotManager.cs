using System.Collections;
using System.Collections.Generic;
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
    #endregion

    #region 프로퍼티
    public QuickSlot[] QuickSlots => _quickSlots;
    public bool IsInit => _isInit;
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
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Lobby")
        {
            Destroy(gameObject);
            return;
        }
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
                OnQuickSlotChanged?.Invoke(i);
            }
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

    #region 키 입력 처리    
    private void UseQuickSlot3()
    {

    }

    private void UseQuickSlot4()
    {

    }

    private void UseQuickSlot5()
    {

    }

    private void UseQuickSlot6()
    {

    }

    private void UseQuickSlot7()
    {

    }

    private void UseQuickSlot8()
    {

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
        _player = player;
    }
    #endregion
}

using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class IngameUIManager : MonoBehaviour
{
    #region 인스펙터
    [Header("Canvas 연결")]
    [SerializeField] private Canvas _canvasHUD_Camera;
    [SerializeField] private Canvas _canvasHUD_OverRay;
    [SerializeField] private Canvas _canvasInteraction;
    [SerializeField] private Canvas _canvasPopup;

    [Header("Panel 연결")]
    [SerializeField] private UI_HUDTransition _hudTransition;
    [SerializeField] private UI_PausePanel _pausePanel;
    [SerializeField] private UI_Inventory _uiInventory;
    [SerializeField] private UI_InventoryWeight _uiInventoryWeight;
    [SerializeField] private UI_Map _mapPanel;
    [SerializeField] private UI_QuestTransition _questTransition;
    [SerializeField] private UI_ItemInfoPanel _itemInfoPanel;
    [SerializeField] private UI_HoverKeyGuide _hoverKeyGuide;
    [SerializeField] private UI_ItemContextMenu _itemContextMenu;
    [SerializeField] private UI_TimeAction _timeAction;
    [SerializeField] private UI_Equipment _uiEquipment;

    [Header("탈출UI 연결")]
    [SerializeField] private UI_EscapeTimer _escapeTimer;

    [Header("드래그 기능 클론 부모 설정")]
    [SerializeField] private Transform _cloneParents;

    [Header("인벤토리 타임액션 시간조절")]
    [SerializeField] private float _inventoryOpenDuration = 0.25f;
    #endregion

    #region 내부 변수
    public static IngameUIManager Instance { get; private set; }
    private IngameCamera _ingameCamera;
    public event Action OnInventoryOpened;
    public event Action OnInventoryClosed;
    private Player _player;
    #endregion

    #region 프로퍼티
    public Transform CloneParents => _cloneParents;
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
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }

        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnDisable()
    {
        if (ItemTransferHandler.Instance != null)
        {
            ItemTransferHandler.Instance.OnItemTransferCompleted -= UpdateInventoryInfoUI;
        }
    }

    void Start()
    {
        _canvasHUD_Camera.enabled = true;
        _canvasHUD_OverRay.enabled = true;
        _canvasInteraction.enabled = true;
        _canvasPopup.enabled = true;

        _pausePanel.gameObject.SetActive(false);
        _uiInventory.gameObject.SetActive(false);
        _questTransition.gameObject.SetActive(false);
        _mapPanel.gameObject.SetActive(false);
        _itemInfoPanel.gameObject.SetActive(false);
        _hoverKeyGuide.gameObject.SetActive(false);
        _itemContextMenu.gameObject.SetActive(false);
        _timeAction.gameObject.SetActive(false);

        // Ingame 키 등록
        InputCommandHub.Instance.RegisterCommands("Player.Pause", new SimpleCommand(OnPause));
        InputCommandHub.Instance.RegisterCommands("Player.Inventory", new SimpleCommand(OnInventory));
        InputCommandHub.Instance.RegisterCommands("Player.Interact", new SimpleCommand(OnInteract));
        InputCommandHub.Instance.RegisterCommands("Player.Map", new SimpleCommand(OnMap));
        InputCommandHub.Instance.RegisterCommands("Player.Quest", new SimpleCommand(OnQuest));

        // Ui 키 등록
        InputCommandHub.Instance.RegisterCommands("Ui.PauseCancel", new SimpleCommand(OnMasterCancel));
        InputCommandHub.Instance.RegisterCommands("Ui.InventoryCancel", new SimpleCommand(OnInventoryCancel));
        InputCommandHub.Instance.RegisterCommands("Ui.MapCancel", new SimpleCommand(OnMapCancel));
        InputCommandHub.Instance.RegisterCommands("Ui.QuestCancel", new SimpleCommand(OnQuestCancel));
        InputCommandHub.Instance.RegisterCommands("Ui.UseItem", new SimpleCommand(OnUseItem));
    }
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Lobby")
        {
            Destroy(gameObject);
            return;
        }
    }

    private void UpdateInventoryInfoUI()
    {
        _uiInventory.UpdateCashAmount(_player.TotalCashAmount);
        _uiInventoryWeight.UpdateWeight(_player.CurrentWeight, _player.MaxCarryWeight);
        _itemContextMenu.Hide();
        _itemInfoPanel.Hide();
        _hoverKeyGuide.Hide();
    }    

    private void OpenInventory()
    {
        UpdateInventoryInfoUI();
        _uiInventory.Open();
        _canvasInteraction.enabled = false;
        OnInventoryOpened?.Invoke();

        _hudTransition.Hide();
        _ingameCamera.SetFocusPlayer(true);
        _player.Movement.SetRotateToMouse(false);
    }

    private void CloseInventory()
    {
        _hoverKeyGuide.Hide();
        _uiInventory.Close();
        _itemInfoPanel.Hide();
        _itemContextMenu.Hide();
        _canvasInteraction.enabled = true;
        OnInventoryClosed?.Invoke();
    }

    #region Ingame 키맵
    private void OnPause()
    {
        _pausePanel.Show();
        _hudTransition.Hide();
        _ingameCamera.SetFocusPlayer(true);
        _player.Movement.SetRotateToMouse(false);
    }

    private void OnInventory()
    {
        _player.PlayerTimeAction.StartInventory(_inventoryOpenDuration, OpenInventory);
    }

    private void OnInteract()
    {
        if (_player.Interaction == null || !_player.Interaction.TryInteract())
        {
            return;
        }

        if (!_player.Interaction.ShouldOpenInventory())
        {
            return;
        }

        OpenInventory();
    }

    private void OnMap()
    {
        _mapPanel.Show();
        _hudTransition.Hide();
        _ingameCamera.SetFocusPlayer(true);
        _player.Movement.SetRotateToMouse(false);
    }

    private void OnQuest()
    {
        _questTransition.Show();
        _hudTransition.Hide();
        _ingameCamera.SetFocusPlayer(true);
        _player.Movement.SetRotateToMouse(false);
    }
    #endregion

    #region Ui 키맵
    private void OnMasterCancel()
    {
        if (_pausePanel.gameObject.activeSelf)
        {
            _hudTransition.Show();
            _pausePanel.Hide();
            _ingameCamera.SetFocusPlayer(false);
            _player.Movement.SetRotateToMouse(true);
            return;
        }

        if (_uiInventory.gameObject.activeSelf)
        {
            CloseInventory();
            _hudTransition.Show();
            _ingameCamera.SetFocusPlayer(false);
            _player.Movement.SetRotateToMouse(true);
            return;
        }

        if (_mapPanel.gameObject.activeSelf)
        {
            _mapPanel.Hide();
            _hudTransition.Show();
            _ingameCamera.SetFocusPlayer(false);
            _player.Movement.SetRotateToMouse(true);
            return;
        }

        if (_questTransition.gameObject.activeSelf)
        {
            _questTransition.Hide();
            _hudTransition.Show();
            _ingameCamera.SetFocusPlayer(false);
            _player.Movement.SetRotateToMouse(true);
            return;
        }

        //_pausePanel.Show();
    }

    private void OnInventoryCancel()
    {
        if (_uiInventory.gameObject.activeSelf)
        {
            CloseInventory();
            _hudTransition.Show();
            _ingameCamera.SetFocusPlayer(false);
            _player.Movement.SetRotateToMouse(true);
        }
    }

    private void OnMapCancel()
    {
        if (_mapPanel.gameObject.activeSelf)
        {
            _mapPanel.Hide();
            _hudTransition.Show();
            _ingameCamera.SetFocusPlayer(false);
            _player.Movement.SetRotateToMouse(true);
        }
    }

    private void OnQuestCancel()
    {
        if (_questTransition.gameObject.activeSelf)
        {
            _questTransition.Hide();
            _hudTransition.Show();
            _ingameCamera.SetFocusPlayer(false);
            _player.Movement.SetRotateToMouse(true);
        }
    }

    private void OnUseItem()
    {
        if (_itemInfoPanel.IsShopMode)
        {
            return;

        }
        UI_SlotBase slot = UI_SlotBase.HoveredSlot;

        if (slot == null)
        {
            return;
        }

        _player.ItemUseHandler.TryUse(slot.SlotCollection, slot.SlotIndex);
        CloseInventory();
    }
    #endregion

    #region 외부 호출 함수
    public void BindPlayerUI(Player player)
    {
        if (player == null)
        {
            Debug.LogError("player = null 확인 필요");
            return;
        }

        _player = player;

        if (_canvasHUD_Camera != null)
        {
            _canvasHUD_Camera.worldCamera = Camera.main;
        }

        GetComponentInChildren<UI_HpGauge>(true)?.Setup(player.Hp);
        GetComponentInChildren<UI_StaminaGauge>(true)?.Setup(player.Stamina, player.transform);
        GetComponentInChildren<UI_Range>(true)?.Setup(player.transform);

        UI_SurvivalGauge[] survival = GetComponentsInChildren<UI_SurvivalGauge>(true);

        foreach (var s in survival)
        {
            s.Setup(player.Survival);
        }

        _uiInventory.Setup(player.Inventory);
        GetComponentInChildren<UI_InteractableMarker>(true)?.Setup(player.Interaction);
        GetComponentInChildren<UI_InteractionPrompt>(true)?.SetUp(player.Interaction);

        if (ItemTransferHandler.Instance != null)
        {
            ItemTransferHandler.Instance.OnItemTransferCompleted += UpdateInventoryInfoUI;
        }

        _itemContextMenu.SetPlayer(player);
        player.GetComponent<PlayerTimeAction>().Init(_timeAction);
        GetComponentInChildren<UI_Equipment>(true)?.Setup(player.EquipmentSlot, player.EquipmentHandler);
    }

    public void RegisterCamera(IngameCamera ingameCamera)
    {
        _ingameCamera = ingameCamera;
    }

    public void StartEscapeTimer(float escapeTime)
    {
        _escapeTimer?.StartUI(escapeTime);
    }

    public void StopEscapeTimer()
    {
        _escapeTimer?.EndUI();
    }

    public void UpdateEscapeTimer(float remainingTime)
    {
        _escapeTimer?.UpdateUI(remainingTime);
    }

    public void ClosePausePanel()
    {
        if (_pausePanel.gameObject.activeSelf)
        {
            _pausePanel.Hide();
            _hudTransition.Show();
            _ingameCamera.SetFocusPlayer(false);
        }
    }

    public void SetQuickMoveTarget(ISlotCollection target)
    {
        _uiInventory.SetQuickMoveTarget(target);
    }

    public void ShowItemInfo(UI_SlotBase slot)
    {
        _itemInfoPanel.Show(slot);
        _itemContextMenu.Hide();
    }

    public void ShowItemInfo(UI_ShopSlot slot)
    {
        _itemInfoPanel.Show(slot);
        _itemContextMenu.Hide();
    }

    public void ShowItemContextMenu(UI_SlotBase slot)
    {
        _itemContextMenu.Show(slot);
    }

    public void ShowHoverKeyGuide(UI_SlotBase slot)
    {
        _hoverKeyGuide.Show(slot);
    }

    public void HideItemInfo()
    {
        _itemInfoPanel.Hide();
    }

    public void HideItemContextMenu()
    {
        _itemContextMenu.Hide();
    }

    public void HideHoverKeyGuide()
    {
        _hoverKeyGuide.Hide();
    }

    public void CloseInventoryForTimeAction()
    {
        if (_uiInventory.gameObject.activeSelf)
        {
            CloseInventory();
            _hudTransition.Show();
            _ingameCamera.SetFocusPlayer(false);
            _player.Movement.SetRotateToMouse(true);
        }
    }
    #endregion
}
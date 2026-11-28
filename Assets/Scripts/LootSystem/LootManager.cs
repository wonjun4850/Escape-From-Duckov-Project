using UnityEngine;

public class LootManager : MonoBehaviour
{
    #region 인스펙터
    [Header("참조")]
    [SerializeField] private UI_Container _uiContainer;
    #endregion

    #region 내부 변수
    private LootContainer _currentContainer = null;
    private Player _player = null;
    #endregion

    private void OnEnable()
    {
        if (IngameUIManager.Instance != null)
        {
            IngameUIManager.Instance.OnInventoryClosed += InventoryClosed;
        }
    }

    private void OnDestroy()
    {
        if (IngameUIManager.Instance != null)
        {
            IngameUIManager.Instance.OnInventoryClosed -= InventoryClosed;
        }
    }

    #region 외부 호출 함수
    public void OpenContainer(LootContainer container)
    {
        if (container == null)
        {
            return;
        }

        if (_currentContainer != null)
        {
            return;
        }

        _currentContainer = container;
        _uiContainer.Open(container);
        IngameUIManager.Instance.SetQuickMoveTarget(container);
    }

    public void InventoryClosed()
    {
        if (_currentContainer == null)
        {
            return;
        }

        IngameUIManager.Instance.SetQuickMoveTarget(null);
        _uiContainer.Close();
        _currentContainer = null;
    }

    public void AutoAddItem(ISlotCollection source, int sourceIndex)
    {
        if (_currentContainer == null || _player == null || _player.Inventory == null)
        {
            return;
        }

        ISlotCollection target = null;

        if (ReferenceEquals(source, _player.Inventory))
        {
            target = _currentContainer;
        }

        else if (ReferenceEquals(source, _currentContainer))
        {
            target = _player.Inventory;
        }

        else
        {
            return;
        }

        if (ItemTransferHandler.Instance == null)
        {
            return;
        }

        ItemTransferHandler.Instance.AutoMoveItem(source, sourceIndex, target);
    }

    public void SetPlayer(Player player)
    {
        _player = player;
    }
    #endregion
}
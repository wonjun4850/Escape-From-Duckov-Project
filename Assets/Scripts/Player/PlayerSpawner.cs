using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSpawner : MonoBehaviour
{
    #region 인스펙터
    [SerializeField] private PlayerDataSO _playerData;
    [SerializeField] private IngameCamera _camera;

    [Header("각 씬에 있는 오브젝트 참조")]
    [SerializeField] private LootManager _lootManager;
    [SerializeField] private WarehouseManager _warehouseManager;
    [SerializeField] private ShopManager _shopManager;
    #endregion

    void Start()
    {
        Spawn();
    }

    private void Spawn()
    {
        if (_playerData == null || _playerData.PlayerPrefab == null)
        {
            Debug.LogError("PlayerSpawner null 확인 필요");
            return;
        }

        GameObject playerObj = Instantiate(_playerData.PlayerPrefab, transform.position, transform.rotation);

        Player player = playerObj.GetComponent<Player>();

        if (player != null)
        {
            player.Init();

            if (_camera != null)
            {
                _camera.SetTarget(player.transform);
            }

            if (IngameUIManager.Instance != null)
            {
                IngameUIManager.Instance.BindPlayerUI(player);
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetPlayer(player);
            }

            if (_lootManager != null)
            {
                _lootManager.SetPlayer(player);
            }

            if (_warehouseManager != null)
            {
                _warehouseManager.SetPlayer(player);
            }

            if (_shopManager != null)
            {
                _shopManager.SetPlayer(player);
            }

            if (QuickSlotManager.Instance != null)
            {
                QuickSlotManager.Instance.SetPlayer(player);
            }

            if (ItemTransferHandler.Instance != null)
            {
                ItemTransferHandler.Instance.SetPlayer(player);
            }
        }

        else
        {
            Debug.LogError("player = null 확인 필요");
        }
    }
}
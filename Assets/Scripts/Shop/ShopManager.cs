using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ShopManager : MonoBehaviour
{
    private class ShopRuntimeData
    {
        public List<ShopItemInstance> Items;
        public float RestockCycle;
        public float RemainingTime;

        public ShopRuntimeData(List<ShopItemInstance> items, float restockCycle, float remainingTime)
        {
            Items = items;
            RestockCycle = restockCycle;
            RemainingTime = remainingTime;
        }
    }

    #region 인스펙터
    [Header("현금 아이템 참조")]
    [SerializeField] private BaseItemDataSO _cashItemData;

    [Header("UI 상점 참조")]
    [SerializeField] private UI_Shop _uiShop;
    #endregion

    #region 내부 변수
    private Dictionary<string, ShopRuntimeData> _shopItems = new Dictionary<string, ShopRuntimeData>();
    private Player _player;
    #endregion

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Update()
    {
        foreach (var shop in _shopItems.Values)
        {
            shop.RemainingTime -= Time.deltaTime;

            if (shop.RemainingTime <= 0f)
            {
                foreach(var item in shop.Items)
                {
                    item.Restock();
                }

                shop.RemainingTime = shop.RestockCycle;
            }
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Lobby")
        {
            Destroy(gameObject);
            return;
        }

        Shop[] shops = FindObjectsOfType<Shop>();

        foreach (var shop in shops)
        {
            shop.SetShopManager(this);
        }
    }

    #region 외부 호출 함수
    public void RegisterShop(ShopDataSO shopData)
    {
        if (shopData == null)
        {
            Debug.LogWarning("ShopDataSO null");
            return;
        }

        if (string.IsNullOrEmpty(shopData.ShopId))
        {
            Debug.LogWarning("ShopId = null or Empty");
            return;
        }

        if (shopData.RestockCycle <= 0f)
        {
            Debug.LogWarning("RestockCycle 값 오류");
            return;
        }

        if (_shopItems.ContainsKey(shopData.ShopId))
        {
            return;
        }

        List<ShopItemInstance> itemList = new List<ShopItemInstance>();

        foreach (var product in shopData.Products)
        {
            if (product.ItemData == null)
            {
                Debug.LogWarning($"[{shopData.ShopName}] 상품 데이터 null");
                continue;
            }

            if (product.BundleAmount < 1)
            {
                Debug.LogWarning($"[{shopData.ShopName}] {product.ItemData.ItemName} BundleAmount 확인 필요");
                continue;
            }

            ShopItemInstance item = new ShopItemInstance(product.ItemData, product.InitStock, product.InitStock, product.BundleAmount);

            itemList.Add(item);
        }

        ShopRuntimeData runtimeData = new ShopRuntimeData(itemList, shopData.RestockCycle, shopData.RestockCycle);

        _shopItems.Add(shopData.ShopId, runtimeData);
    }

    public IReadOnlyList<ShopItemInstance> GetShopItems(string shopId)
    {
        if (string.IsNullOrEmpty(shopId))
        {
            return null;
        }

        if (!_shopItems.TryGetValue(shopId, out var runtimeData))
        {
            return null;
        }

        return runtimeData.Items;
    }

    public float GetRestockRemainingTime(string shopId)
    {
        if (string.IsNullOrEmpty(shopId))
        {
            return -1f;
        }

        if (!_shopItems.TryGetValue(shopId, out var runtimeData))
        {
            return -1f;
        }

        return runtimeData.RemainingTime;
    }

    public bool TryBuyItem(ShopItemInstance shopItem)
    {
        if (shopItem.CurrentStock <= 0)
        {
            return false;
        }

        if (_player.TotalCashAmount < shopItem.TotalPrice)
        {
            return false;
        }

        ItemInstance item = new ItemInstance(shopItem.ItemData, shopItem.BundleAmount, shopItem.MaxUse);

        if (!_player.Inventory.CanAddItem(item))
        {
            return false;
        }

        if (!_player.Inventory.TryRemoveItem("m_cash", shopItem.TotalPrice))
        {
            return false;
        }

        _player.Inventory.TryAddItem(item);
        shopItem.Decrease();

        return true;
    }

    public bool TrySellItem(ISlotCollection slot, int index)
    {
        if (slot == null)
        {
            return false;
        }

        ItemInstance item = slot.GetItem(index);

        if (item == null)
        {
            return false;
        }

        
        ItemInstance cash = new ItemInstance(_cashItemData, item.TotalPrice, 0f);

        if (!_player.Inventory.CanAddItem(cash))
        {
            return false;
        }

        slot.SetItem(index, null);
        _player.Inventory.TryAddItem(cash);
        return true;
    }

    public void SetPlayer(Player player)
    {
        _player = player;
    }

    public void OpenShop(Shop shop)
    {
        if (shop == null || _uiShop == null)
        {
            return;
        }

        _uiShop.Open(shop);
    }

    public void CloseShop()
    {
        if (_uiShop == null)
        {
            return;
        }

        _uiShop.Close();
    }
    #endregion
}
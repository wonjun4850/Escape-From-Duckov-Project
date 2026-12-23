using UnityEngine;

public class Shop : MonoBehaviour, IInteractable
{
    #region 인터페이스 구현
    public void Interact(Player player)
    {
        if (_shopManager == null)
        {
            return;
        }

        _shopManager.OpenShop(this);
    }

    public string ObjectName => _shopData != null ? _shopData.ShopName : "";
    #endregion

    #region 인스펙터
    [Header("SO")]
    [SerializeField] private ShopDataSO _shopData;
    #endregion

    #region 내부 변수
    private ShopManager _shopManager;
    #endregion

    #region 프로퍼티
    public string ShopId => _shopData.ShopId;
    #endregion

    #region 외부 호출 함수
    public void SetShopManager(ShopManager shopManager)
    {
        _shopManager = shopManager;
        _shopManager.RegisterShop(_shopData);
    }
    #endregion
}
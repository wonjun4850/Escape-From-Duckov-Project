using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Data (SO)/ShopDataSO", fileName = "ShopDataSO")]
public class ShopDataSO : ScriptableObject
{
    [System.Serializable]
    public class ShopItem
    {
        [SerializeField] private BaseItemDataSO itemData;
        [SerializeField] private int initStock;
        [SerializeField] private int bundleAmount;

        public BaseItemDataSO ItemData => itemData;
        public int InitStock => initStock;
        public int BundleAmount => bundleAmount;
    }

    #region 인스펙터
    [Header("상점 정보")]
    [SerializeField] private string _shopId;
    [SerializeField] private string _shopName;

    [Header("재입고 주기")]
    [SerializeField] private float _restockCycle;

    [Header("상품 목록")]
    [SerializeField] private List<ShopItem> _products = new List<ShopItem>();
    #endregion

    #region 프로퍼티
    public string ShopId => _shopId;
    public string ShopName => _shopName;
    public float RestockCycle => _restockCycle;
    public IReadOnlyList<ShopItem> Products => _products;
    #endregion
}
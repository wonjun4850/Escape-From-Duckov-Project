using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UI_ShopPanel : MonoBehaviour
{
    #region 인스펙터
    [Header("상점 이름 텍스트")]
    [SerializeField] private TextMeshProUGUI _shopNameText;
    [Header("재입고 남은 시간 텍스트")]
    [SerializeField] private TextMeshProUGUI _restockRemainingTimeText;
    [Space(16)]
    [Header("상점 매니저 참조")]
    [SerializeField] private ShopManager _shopManager;
    [Header("슬롯 참조")]
    [SerializeField] private UI_ShopSlot[] _slots;
    #endregion

    #region 내부 변수
    private Shop _currentShop;
    private IReadOnlyList<ShopItemInstance> _shopItems;
    private Coroutine _restockRoutine;
    #endregion

    private void OnDisable()
    {
        StopRestockRoutine();
    }

    private void UpdateSlots()
    {
        int totalCount = _shopItems.Count;

        for (int i = 0; i < _slots.Length; i++)
        {
            bool active = i < totalCount;

            _slots[i].gameObject.SetActive(active);

            if (!active)
            {
                continue;
            }

            _slots[i].SetSlot(_shopItems[i]);
        }
    }

    private IEnumerator CO_UpdateRestockTime()
    {
        while(true)
        {
            int remainTime = Mathf.CeilToInt(_shopManager.GetRestockRemainingTime(_currentShop.ShopId));

            _restockRemainingTimeText.text = remainTime.ToString();

            yield return new WaitForSeconds(1f);
        }        
    }

    private void StopRestockRoutine()
    {
        if (_restockRoutine != null)
        {
            StopCoroutine(_restockRoutine);
            _restockRoutine = null;
        }
    }

    #region 외부 호출 함수
    public void Setup(Shop shop)
    {
        if (shop == null)
        {
            return;
        }

        _currentShop = shop;
        _shopItems = _shopManager.GetShopItems(_currentShop.ShopId);

        if (_shopItems == null)
        {
            return;
        }

        _shopNameText.text = _currentShop.ObjectName;

        StopRestockRoutine();
        _restockRoutine = StartCoroutine(CO_UpdateRestockTime());

        UpdateSlots();
    }
    #endregion
}
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_WarehousePageButton : MonoBehaviour
{
    #region 인스펙터
    [Header("참조")]
    [SerializeField] private UI_Warehouse _uiWarehouse;

    [Header("버튼")]
    [SerializeField] private GameObject[] _buttons;
    #endregion

    private void Awake()
    {
        if (_uiWarehouse == null)
        {
            Debug.LogError("UI_WarehousePageButton 참조 연결 Null");
        }

        for(int i = 0; i < _buttons.Length; i++)
        {
            _buttons[i].SetActive(false);
        }
    }

    #region 외부 호출 함수
    public void UpdatePageButtons()
    {
        for (int i = 0; i < _buttons.Length; i++)
        {
            _buttons[i].SetActive(i < _uiWarehouse.TotalPages);
        }
    }
    #endregion

    #region 버튼 함수
    public void OnClickButton(int pageIndex)
    {
        if (_uiWarehouse == null)
        {
            return;
        }

        _uiWarehouse.ChangePage(pageIndex);
    }
    #endregion
}

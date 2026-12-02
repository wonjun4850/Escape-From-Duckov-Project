using System;
using UnityEngine;
using UnityEngine.UI;

public class UI_WarehousePageSelector : MonoBehaviour
{
    #region 인스펙터
    [Header("버튼 참조")]
    [SerializeField] private Image[] _buttonImages;

    [Header("버튼 색상")]
    [SerializeField] private Color _normalColor = Color.white;
    [SerializeField] private Color _selectedColor = Color.yellow;
    #endregion

    #region 내부 변수
    private int _selectedIndex = -1;
    public event Action<int> OnPageChanged;
    #endregion

    private void Awake()
    {
        for (int i = 0; i < _buttonImages.Length; i++)
        {
            _buttonImages[i].gameObject.SetActive(false);
        }
    }

    #region 외부 호출 함수
    public void SelectPage(int index)
    {
        if (index < 0 || index >= _buttonImages.Length)
        {
            return;
        }

        if (index == _selectedIndex)
        {
            return;
        }

        if (_selectedIndex >= 0)
        {
            _buttonImages[_selectedIndex].color = _normalColor;
        }

        _buttonImages[index].color = _selectedColor;
        _selectedIndex = index;
        OnPageChanged?.Invoke(_selectedIndex);
    }

    public void ActivePage(int pageCount)
    {
        for (int i = 0; i < _buttonImages.Length; i++)
        {
            _buttonImages[i].gameObject.SetActive(i < pageCount);
        }
    }
    #endregion
}
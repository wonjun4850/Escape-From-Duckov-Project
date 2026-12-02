using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_WarehouseFilterSelector : MonoBehaviour
{
    #region 인스펙터
    [Header("버튼 이미지")]
    [SerializeField] private Image[] _buttonImages;

    [Header("버튼 색상")]
    [SerializeField] private Color _normalColor = Color.white;
    [SerializeField] private Color _hoverColor = Color.gray;
    [SerializeField] private Color _selectedColor = Color.yellow;

    [Header("필터 이름")]
    [SerializeField] private string[] _filterNames;

    [Header("호버 설명창")]
    [SerializeField] private GameObject _hoverInfo;
    [SerializeField] private RectTransform _hoverInfoRect;
    [SerializeField] private TextMeshProUGUI _hoverInfoText;
    [SerializeField] private Vector3 _hoverPositionOffset;
    #endregion

    #region 내부 변수
    private int _selectedIndex = -1;
    public event System.Action<int> OnFilterChanged;
    #endregion

    #region 외부 호출 함수
    public void SelectButton(int index)
    {
        if (index < 0 || index >= _buttonImages.Length)
        {
            return;
        }

        if (_selectedIndex == index)
        {
            return;
        }

        if (_selectedIndex >= 0)
        {
            _buttonImages[_selectedIndex].color = _normalColor;
        }

        _buttonImages[index].color = _selectedColor;

        _selectedIndex = index;
        OnFilterChanged?.Invoke(_selectedIndex);
    }

    public void HoverButton(int index)
    {
        if (index < 0 || index >= _buttonImages.Length)
        {
            return;
        }
                
        _hoverInfoRect.position = _buttonImages[index].rectTransform.position + _hoverPositionOffset;
        _hoverInfoText.text = _filterNames[index];
        _hoverInfo.SetActive(true);

        if (_selectedIndex == index)
        {
            return;
        }

        _buttonImages[index].color = _hoverColor;
    }

    public void ExitButton(int index)
    {
        if (index < 0 || index >= _buttonImages.Length)
        {
            return;
        }

        _hoverInfo.SetActive(false);

        if (_selectedIndex == index)
        {
            return;
        }

        _buttonImages[index].color = _normalColor;
    }
    #endregion
}
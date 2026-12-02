using UnityEngine;
using UnityEngine.EventSystems;
using DG.Tweening;

public class UI_WarehouseButtonEffect : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    #region 인스펙터
    [Header("연출 설정")]
    [SerializeField] private int _buttonIndex;
    [SerializeField] private float _downScale = 0.9f;
    [SerializeField] private float _duration = 0.2f;

    [Header("참조(필요한것만 드래그)")]
    [SerializeField] private UI_WarehouseFilterSelector _filterSelector;
    [SerializeField] private UI_WarehousePageSelector _pageSelector;
    #endregion

    public void OnPointerDown(PointerEventData eventData)
    {
        this.transform.DOKill();
        this.transform.DOScale(_downScale, _duration).SetEase(Ease.OutBack);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        this.transform.DOKill();
        this.transform.DOScale(1f, _duration).SetEase(Ease.OutBack);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (_filterSelector != null)
        {
            _filterSelector.HoverButton(_buttonIndex);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (_filterSelector != null)
        {
            _filterSelector.ExitButton(_buttonIndex);
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (_filterSelector != null)
        {
            _filterSelector.SelectButton(_buttonIndex);
        }

        if (_pageSelector != null)
        {
            _pageSelector.SelectPage(_buttonIndex);
        }
    }
}
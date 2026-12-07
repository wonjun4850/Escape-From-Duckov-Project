using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class UI_ItemContextMenuEffect : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    #region 인스펙터
    [SerializeField] private RectTransform _rectTransform;
    [SerializeField] private float _punchScale = 0.95f;
    [SerializeField] private float _duration = 0.1f;
    [SerializeField] private int _vibrato = 6;
    [SerializeField] private float _elasticity = 0.6f;

    [Header("참조")]
    [SerializeField] private UI_ItemContextMenu _itemContextMenu;
    #endregion

    #region 내부 변수
    private Vector3 _originScale;
    #endregion

    private void Awake()
    {
        _originScale = _rectTransform.localScale;
    }

    private void OnDisable()
    {
        _rectTransform.DOKill();
        _rectTransform.localScale = _originScale;
    }

    private void PlayPunch()
    {
        _rectTransform.DOKill();
        _rectTransform.localScale = _originScale;
        _rectTransform.DOPunchScale(Vector3.one * _punchScale, _duration, _vibrato, _elasticity);
    }

    #region UI 이벤트
    public void OnPointerDown(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left || eventData.button == PointerEventData.InputButton.Right)
        {
            PlayPunch();
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left || eventData.button == PointerEventData.InputButton.Right)
        {
            PlayPunch();
        }

        if (eventData.button == PointerEventData.InputButton.Right)
        {
            _itemContextMenu.Hide();
        }
    }
    #endregion    
}
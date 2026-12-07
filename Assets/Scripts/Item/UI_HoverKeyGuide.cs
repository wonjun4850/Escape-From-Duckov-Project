using DG.Tweening;
using UnityEngine;

public class UI_HoverKeyGuide : MonoBehaviour
{
    #region 인스펙터
    [SerializeField] private RectTransform _rect;
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private float _duration = 0.1f;
    [SerializeField] private GameObject _useable;
    [SerializeField] private GameObject _splitalbe;
    [SerializeField] private GameObject _quickSlotalbe;

    [Header("UI 위치 보정값")]
    [SerializeField] private Vector3 _uiPositionOffset;
    #endregion

    #region 내부 변수
    private Vector3[] _corners = new Vector3[4];
    #endregion

    private void OnDisable()
    {
        _canvasGroup.DOKill();
        _canvasGroup.alpha = 0f;
    }

    private void Update()
    {
        if (gameObject.activeSelf)
        {
            SetPosition();
        }
    }

    private void SetPosition()
    {
        _rect.position = Input.mousePosition + _uiPositionOffset;
        _rect.GetWorldCorners(_corners);

        float x = 0f;
        float y = 0f;

        if (_corners[2].x > Screen.width)
        {
            x = Screen.width - _corners[2].x;
        }

        if (_corners[2].y < 0)
        {
            y = -_corners[2].y;
        }

        _rect.position += new Vector3(x, y, 0f);
    }

    private void Appear()
    {
        if (_canvasGroup == null)
        {
            return;
        }

        _canvasGroup.DOKill();
        this.gameObject.SetActive(true);
        _canvasGroup.DOFade(1f, _duration);
    }

    private void Disappear()
    {
        if (_canvasGroup == null)
        {
            return;
        }

        _canvasGroup.DOKill();
        _canvasGroup.DOFade(0f, _duration).OnComplete(() => this.gameObject.SetActive(false));
    }

    #region 외부 호출 함수
    public void Show(UI_SlotBase slot)
    {
        if (slot == null)
        {
            Hide();
            return;
        }

        ItemInstance item = slot.SlotCollection.GetItem(slot.SlotIndex);

        if (item == null)
        {
            Hide();
            return;
        }

        _useable.SetActive(false);
        _splitalbe.SetActive(false);
        _quickSlotalbe.SetActive(false);

        if (item.ItemData is ConsumableItemDataSO)
        {
            _useable.SetActive(true);
            _quickSlotalbe.SetActive(true);
        }

        if (item.Amount > 1)
        {
            _splitalbe.SetActive(true);
        }

        SetPosition();
        Appear();
    }

    public void Hide()
    {
        Disappear();
    }
    #endregion
}
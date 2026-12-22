using UnityEngine;
using DG.Tweening;

public class UI_Shop : MonoBehaviour
{
    #region 인스펙터
    [Header("페이드 설정")]
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private float _duration = 0.25f;

    [Header("아이템 정보 패널 참조")]
    [SerializeField] private UI_ItemInfoPanel _infoPanel;
    #endregion

    #region 내부 변수
    private Shop _currentShop;
    #endregion

    private void Awake()
    {
        if (_canvasGroup == null)
        {
            Debug.LogError("상점 캔버스그룹 컴포넌트 없음");
            return;
        }

        if (_infoPanel == null)
        {
            Debug.LogError("상점 아이템정보 패널 참조 null");
            return;
        }

        _canvasGroup.alpha = 0f;
    }

    private void Appear()
    {
        _canvasGroup.DOKill();
        _canvasGroup.alpha = 0f;
        this.gameObject.SetActive(true);
        _canvasGroup.DOFade(1f, _duration);
    }

    private void Disappear()
    {
        _canvasGroup.DOKill();
        _canvasGroup.DOFade(0f, _duration).OnComplete(() => this.gameObject.SetActive(false));
    }

    #region 외부 호출 함수
    public void Open(Shop shop)
    {
        if (shop == null)
        {
            return;
        }

        _infoPanel.SetShopMode(true);
        _currentShop = shop;
        Appear();
    }

    public void Close()
    {
        Disappear();
        _currentShop = null;
        _infoPanel.SetShopMode(false);
        //_infoPanel.Hide();
    }
    #endregion
}
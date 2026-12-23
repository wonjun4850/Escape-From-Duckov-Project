using DG.Tweening;
using TMPro;
using UnityEngine;

public class UI_ShopMessage : MonoBehaviour
{
    #region 인스펙터
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private float _fadeDuration = 0.25f;
    [SerializeField] private float _holdDuration = 2f;
    #endregion

    #region 내부 변수
    private Sequence _sequence;
    #endregion

    private void Awake()
    {
        _canvasGroup.alpha = 0f;
        gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        _sequence?.Kill();
    }

    public void ShowBuyComplete(string itemName)
    {
        ShowMessage($"{itemName} 구매 완료");
    }

    public void ShowSellComplete(string itemName)
    {
        ShowMessage($"{itemName} 판매 완료");
    }

    private void ShowMessage(string message)
    {
        _sequence?.Kill();

        _messageText.text = message;
        gameObject.SetActive(true);
        _canvasGroup.alpha = 0f;

        _sequence = DOTween.Sequence();

        _sequence.Append(_canvasGroup.DOFade(1f, _fadeDuration));
        _sequence.AppendInterval(_holdDuration);
        _sequence.Append(_canvasGroup.DOFade(0f, _fadeDuration));

        _sequence.OnComplete(() =>
        {
            gameObject.SetActive(false);
        });
    }
}

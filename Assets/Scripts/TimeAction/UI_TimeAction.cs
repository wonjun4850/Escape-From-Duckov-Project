using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;

public class UI_TimeAction : MonoBehaviour
{
    #region 인스펙터
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private RectMask2D _mask;

    [Header("페이드 연출 설정")]
    [SerializeField] private float _duration = 0.2f;
    #endregion

    #region 내부 변수

    #endregion

    private void Awake()
    {
        _canvasGroup.alpha = 0f;
    }

    private void OnDisable()
    {
        _canvasGroup.DOKill();
        _canvasGroup.alpha = 0f;
        _mask.padding = Vector4.zero;
    }

    private void Appear()
    {
        if (_canvasGroup == null)
        {
            return;
        }
        _canvasGroup.DOKill();
        _canvasGroup.alpha = 0f;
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
    public void Show()
    {
        _mask.padding = Vector4.zero;
        Appear();
    }

    public void Hide()
    {
        Disappear();
    }

    public void SetProgress(float progress)
    {
        float width = _mask.rectTransform.rect.width;
        float padding = width * (1f - progress);
        _mask.padding = new Vector4(0, 0, padding, 0);
    }
    #endregion
}
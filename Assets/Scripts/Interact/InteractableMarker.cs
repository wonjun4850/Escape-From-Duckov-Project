using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class InteractableMarker : MonoBehaviour
{
    #region 인스펙터
    [Header("참조")]
    [SerializeField] private CanvasGroup _canvasGroup;
    [SerializeField] private RectTransform _fillCircle;
    [SerializeField] private RectTransform _emptyCircle;

    [Header("서칭 완료 후 교체할 이미지/스프라이트")]
    [SerializeField] private Image _fillCircleImage;
    [SerializeField] private Sprite _checkSprite;

    [Header("연출 설정")]
    [SerializeField] private float _duration = 0.2f;
    [SerializeField] private float _RoopDuration = 0.8f;
    [SerializeField] private float _scaleValue = 0.8f;
    [SerializeField] private float _heightOffset = 1f;
    #endregion

    #region 내부 변수
    private Sequence _sq;
    private Transform _target;
    private Camera _camera;
    private bool _isSearched = false;
    #endregion

    void LateUpdate()
    {
        if (_target == null || _camera == null)
        {
            return;
        }

        this.transform.position = _camera.WorldToScreenPoint(_target.position + Vector3.up * _heightOffset);
    }

    private void PlayLoopSequence()
    {
        float loopFillScale = _scaleValue * 0.1f;
        float loopEmptyScale = _scaleValue * 0.35f;

        _fillCircle.DOScale(loopFillScale, _RoopDuration).SetLoops(-1, LoopType.Yoyo);
        _emptyCircle.DOScale(loopEmptyScale, _RoopDuration).SetLoops(-1, LoopType.Yoyo);
    }

    #region 외부 호출 함수
    public void Init(Transform target, out bool isSuccess)
    {
        isSuccess = false;

        if (Camera.main == null)
        {
            Debug.LogError("마커 메인캠 null");
            return;
        }

        if (_canvasGroup == null || _fillCircle == null || _emptyCircle == null)
        {
            Debug.LogError("마커 참조 null");
            return;
        }

        _target = target;
        _camera = Camera.main;

        _canvasGroup.alpha = 0f;
        _fillCircle.localScale = Vector3.one * (_scaleValue * 0.15f);
        _emptyCircle.localScale = Vector3.one * (_scaleValue * 0.6f);
        isSuccess = true;
    }

    public void PlayMarkerSequence()
    {
        _sq?.Kill();

        _sq = DOTween.Sequence();

        float fillEnter = _scaleValue * 0.08f;
        float emptyEnter = _scaleValue * 0.4f;

        if (_isSearched)
        {
            fillEnter = _scaleValue * 0.15f;
            emptyEnter = _scaleValue * 0.3f;

            _fillCircleImage.sprite = _checkSprite;
        }

        _sq.Append(_canvasGroup.DOFade(1f, _duration));
        _sq.Join(_fillCircle.DOScale(fillEnter, _duration));
        _sq.Join(_emptyCircle.DOScale(emptyEnter, _duration));

        _sq.OnComplete(() =>
        {
            if (_isSearched)
            {
                return;
            }

            PlayLoopSequence();
        });
    }

    public void ExitMarkerSequence()
    {
        _fillCircle?.DOKill();
        _emptyCircle?.DOKill();

        _sq?.Kill();

        _sq = DOTween.Sequence();

        float fillExit = _scaleValue * 0.125f;
        float emptyExit = _scaleValue * 0.6f;

        _sq.Append(_canvasGroup.DOFade(0f, _duration));
        _sq.Join(_fillCircle.DOScale(fillExit, _duration));
        _sq.Join(_emptyCircle.DOScale(emptyExit, _duration));

        _sq.OnComplete(() =>
        {
            Destroy(this.gameObject);
        });
    }

    public void RemoveImmediately()
    {
        _sq?.Kill();

        _fillCircle?.DOKill();
        _emptyCircle?.DOKill();

        Destroy(gameObject);
    }

    public void SetSearched()
    {
        _isSearched = true;
        _fillCircle?.DOKill();
        _emptyCircle?.DOKill();
        _sq?.Kill();
        _fillCircle.localScale = Vector3.one * (_scaleValue * 0.15f);
        _emptyCircle.localScale = Vector3.one * (_scaleValue * 0.3f);
        
        _fillCircleImage.sprite = _checkSprite;
    }

    public void InitSearchedState()
    {
        _isSearched = true;
    }
    #endregion
}
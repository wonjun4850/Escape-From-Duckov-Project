using UnityEngine;
using DG.Tweening;
using TMPro;
using UnityEngine.UI;

public class UI_ItemSplit : MonoBehaviour
{
    #region 인스펙터
    [Header("캔버스 그룹")]
    [SerializeField] private CanvasGroup _canvasGroup;

    [Header("슬라이더")]
    [SerializeField] private Slider _slider;

    [Header("슬라이더 값 텍스트")]
    [SerializeField] private TextMeshProUGUI _sliderValueText;

    [Header("버튼 텍스트")]
    [SerializeField] private TextMeshProUGUI _buttonText;

    [Header("연출 설정")]
    [SerializeField] private float _duration = 0.2f;
    #endregion

    #region 내부 변수
    private ItemInstance _itemInstance;
    private ISlotCollection _source;
    private ISlotCollection _target;
    private int _sourceIndex;
    private int _targetIndex;
    private bool _onlyOnce = false;
    #endregion

    private void Awake()
    {
        Init();

        _slider.onValueChanged.AddListener((value) => _sliderValueText.text = Mathf.RoundToInt(value).ToString());
    }

    private void OnDisable()
    {
        _canvasGroup.DOKill();
        _itemInstance = null;
        _source = null;
        _target = null;
        _sourceIndex = -1;
        _targetIndex = -1;
        Init();
        gameObject.SetActive(false);
    }

    private void Init()
    {
        _canvasGroup.alpha = 0f;
        _buttonText.text = "분할";
        _onlyOnce = false;
    }

    private void AppearAnim()
    {
        _canvasGroup.DOKill();
        this.gameObject.SetActive(true);
        _canvasGroup.DOFade(1f, _duration);
    }

    private void DisappearAnim()
    {
        _canvasGroup.DOKill();
        _onlyOnce = true;
        _buttonText.text = "완료!";
        _canvasGroup.DOFade(0f, _duration).OnComplete(() => this.gameObject.SetActive(false));
    }

    #region 외부 호출 함수
    public void StartSplit(ISlotCollection source, int sourceIndex, ISlotCollection target, int targetIndex, ItemInstance item)
    {
        if (item == null || item.Amount < 2)
        {
            return;
        }

        IngameUIManager.Instance.HideItemContextMenu();
        IngameUIManager.Instance.HideItemInfo();

        _source = source;
        _sourceIndex = sourceIndex;
        _target = target;
        _targetIndex = targetIndex;
        _itemInstance = item;


        _slider.minValue = 1;
        _slider.maxValue = _itemInstance.Amount - 1;
        _slider.value = _itemInstance.Amount / 2;
        _sliderValueText.text = Mathf.RoundToInt(_slider.value).ToString();

        AppearAnim();
    }
    #endregion

    #region 버튼 함수
    public void OnClickSplitButton()
    {
        if (_onlyOnce)
        {
            return;
        }

        int splitAmount = Mathf.RoundToInt(_slider.value);

        ItemTransferHandler.Instance.SplitItem(_source, _sourceIndex, _target, _targetIndex, splitAmount);

        DisappearAnim();
    }
    #endregion
}
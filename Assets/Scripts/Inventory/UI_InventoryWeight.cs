using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_InventoryWeight : MonoBehaviour
{
    #region 인스펙터
    [Header("중량 게이지")]
    [SerializeField] private RectMask2D _gaugeMask2D;
    [SerializeField] private Image _gaugeImage;

    [Header("중량 텍스트")]
    [SerializeField] private TextMeshProUGUI _weightText;

    [Header("비율에 따른 색 설정")]
    [SerializeField] private Color _lightColor = Color.green;
    [SerializeField] private Color _normalColor = Color.white;
    [SerializeField] private Color _heavyColor = Color.red;

    [Header("색션 마크")]
    [SerializeField] private Image _sectionMark1;
    [SerializeField] private Image _sectionMark2;

    [Header("비율에 따른 색 설정")]
    [SerializeField] private Color _underColor = Color.green;
    [SerializeField] private Color _overColor = Color.white;
    #endregion

    private void Awake()
    {
        if (_gaugeMask2D == null || _gaugeImage == null || _weightText == null || _sectionMark1 == null || _sectionMark2 == null)
        {
            Debug.LogError("UI_InventoryWeight 참조 Null");
        }
    }

    #region 내부 변수
    private void SetPadding(float ratio)
    {
        float width = _gaugeMask2D.rectTransform.rect.width;
        float padding = width * (1f - ratio);
        _gaugeMask2D.padding = new Vector4(0, 0, padding, 0);
    }

    private void SetColorByRatio(float ratio)
    {
        if (ratio < 0)
        {
            Debug.LogWarning("ratio = 음수 확인 필요");
            return;
        }

        if (ratio <= 0.25f)
        {
            _gaugeImage.color = _lightColor;
            _weightText.color = _lightColor;
            _sectionMark1.color = _underColor;
            _sectionMark2.color = _underColor;
        }

        else if (ratio <= 0.75f)
        {
            _gaugeImage.color = _normalColor;
            _weightText.color = _normalColor;
            _sectionMark1.color = _overColor;
            _sectionMark2.color = _underColor;
        }

        else
        {
            _gaugeImage.color = _heavyColor;
            _weightText.color = _heavyColor;
            _sectionMark1.color = _overColor;
            _sectionMark2.color = _overColor;
        }
    }
    #endregion

    #region 외부 호출 함수
    public void UpdateWeight(float currentWeight, float maxWeight)
    {
        if (maxWeight <= 0f)
        {
            Debug.LogWarning("최대 중량 = 음수 확인 필요");
            return;
        }

        float ratio = Mathf.Clamp01(currentWeight / maxWeight);

        SetPadding(ratio);
        SetColorByRatio(ratio);

        _weightText.text = $"{currentWeight:0.#}/{maxWeight:0.#}kg";
    }
    #endregion
}
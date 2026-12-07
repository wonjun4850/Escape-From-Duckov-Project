using UnityEngine;
using UnityEngine.UI;

public class ItemInfoScrollLineController : MonoBehaviour
{
    #region 인스펙터
    [Header("라인 오브젝트")]
    [SerializeField] private Image _topLine;
    [SerializeField] private Image _bottomLine;

    [Header("스크롤 오브젝트")]
    [SerializeField] private ScrollRect _scrollRect;
    #endregion

    private void OnEnable()
    {
        if (_scrollRect == null)
        {
            return;
        }

        _scrollRect.onValueChanged.AddListener(OnScrollValueChanged);
        _scrollRect.verticalNormalizedPosition = 1f;
        UpdateLineVisibleState();
    }

    private void OnDisable()
    {
        if (_scrollRect == null)
        {
            return;
        }

        _scrollRect.onValueChanged.RemoveListener(OnScrollValueChanged);
    }

    private void OnScrollValueChanged(Vector2 arg0)
    {
        UpdateLineVisibleState();
    }

    private void UpdateLineVisibleState()
    {
        if (_scrollRect == null || _topLine == null || _bottomLine == null)
        {
            return;
        }

        float scrollValue = _scrollRect.verticalNormalizedPosition;
        float topLineAlpha = scrollValue >= 0.99f ? 0f : 1f;
        float bottomLineAlpha = scrollValue <= 0.01f ? 0f : 1f;

        SetLineAlpha(_topLine, topLineAlpha);
        SetLineAlpha(_bottomLine, bottomLineAlpha);
    }

    private void SetLineAlpha(Image line, float alpha)
    {
        if (line == null)
        {
            return;
        }

        Color color = line.color;
        color.a = alpha;
        line.color = color;
    }
}
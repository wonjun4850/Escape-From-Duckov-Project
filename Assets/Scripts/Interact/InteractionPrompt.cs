using TMPro;
using UnityEngine;

public class InteractionPrompt : MonoBehaviour
{
    #region 인스펙터
    [Header("텍스트 참조 (갱신용)")]
    [SerializeField] private TextMeshProUGUI _nameText;

    [Header("보정값")]
    [SerializeField] private float _heightOffset = 1f;
    #endregion

    #region 내부 변수
    private Transform _target;
    private Camera _camera;
    #endregion

    void LateUpdate()
    {
        if (_target == null || _camera == null)
        {
            return;
        }

        this.transform.position = _camera.WorldToScreenPoint(_target.position + Vector3.up * _heightOffset);
    }

    #region 외부 호출 함수
    public void Init(Transform target)
    {
        if (_nameText == null)
        {
            return;
        }

        _target = target;
        _camera = Camera.main;
        _nameText.text = "";
    }

    public void Show(IInteractable target)
    {
        if (target == null)
        {
            return;
        }

        _nameText.text = target.ObjectName ?? "";
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        this.gameObject.SetActive(false);
    }
    #endregion
}

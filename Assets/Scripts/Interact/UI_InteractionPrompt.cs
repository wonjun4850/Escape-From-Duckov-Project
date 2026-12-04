using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_InteractionPrompt : MonoBehaviour
{
    #region 인스펙터
    [Header("참조")]
    [SerializeField] private InteractionPrompt _prompt;
    #endregion

    #region 내부 변수
    private Interaction _interaction;
    #endregion

    private void Awake()
    {
        if (_prompt == null)
        {
            Debug.LogError("UI_InteractionPrompt 참조 Null");
            return;
        }
    }

    private void OnDestroy()
    {
        UnBind();
    }

    private void UnBind()
    {
        if (_interaction != null)
        {
            _interaction.OnCurrentTargetChanged -= OnCurrentTargetChanged;
        }
    }

    private void OnCurrentTargetChanged(IInteractable interactable)
    {
        if (interactable == null)
        {
            _prompt.Hide();
            return;
        }

        if (!(interactable is MonoBehaviour targetMono))
        {
            _prompt.Hide();
            return;
        }

        _prompt.Init(targetMono.transform);
        _prompt.Show(interactable);
    }

    #region 외부 호출 함수
    public void SetUp(Interaction interaction)
    {
        UnBind();

        _interaction = interaction;

        if (_interaction != null)
        {
            _interaction.OnCurrentTargetChanged += OnCurrentTargetChanged;
        }

        else
        {
            Debug.LogError("UI_InteractionMessage Interaction = null");
        }
    }
    #endregion
}

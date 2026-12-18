using System;
using UnityEngine;

public class PlayerTimeAction : MonoBehaviour
{
    #region 내부 변수
    private UI_TimeAction _uiTimeAction;
    private TimeAction _timeAction = new TimeAction();
    private Action _onComplete;
    private PlayerMovement _movement;
    public event Action OnActionEnded;
    #endregion

    private void Start()
    {
        InputCommandHub.Instance.RegisterCommands("Player.CancelAction", new SimpleCommand(CancelAction));
        _movement = GetComponent<PlayerMovement>();
    }

    private void OnEnable()
    {
        _timeAction.OnProgress += Progress;
        _timeAction.OnComplete += Complete;
        _timeAction.OnCancel += Cancel;

    }

    private void OnDisable()
    {
        _timeAction.OnProgress -= Progress;
        _timeAction.OnComplete -= Complete;
        _timeAction.OnCancel -= Cancel;

        if (_timeAction.IsRunning)
        {
            _timeAction.Cancel();
        }

        if (InputCommandHub.Instance != null)
        {
            InputCommandHub.Instance.SetTimeActionState(false);
        }

        _uiTimeAction.Hide();
    }

    private void Progress(float progress)
    {
        _uiTimeAction.SetProgress(progress);
    }

    private void Complete()
    {
        _uiTimeAction.Hide();
        _onComplete?.Invoke();
        _onComplete = null;
        InputCommandHub.Instance.SetTimeActionState(false);
        OnActionEnded?.Invoke();
    }

    private void Cancel()
    {
        _uiTimeAction.Hide();
        _onComplete = null;
        InputCommandHub.Instance.SetTimeActionState(false);
        OnActionEnded?.Invoke();
    }

    private bool TryStartAction(float duration, Action onComplete)
    {
        if (duration <= 0f)
        {
            return false;
        }

        if (_timeAction.IsRunning)
        {
            return false;
        }

        _onComplete = onComplete;

        _movement.StopRunning();
        _uiTimeAction.Show();
        _timeAction.Start(duration);
        InputCommandHub.Instance.SetTimeActionState(true);
        return true;
    }

    private void CancelAction()
    {
        if (!_timeAction.IsRunning)
        {
            return;
        }

        _timeAction.Cancel();
    }

    #region 외부 호출 함수
    public void Init(UI_TimeAction timeAction)
    {
        _uiTimeAction = timeAction;
    }

    public bool StartPortal(float duration, Action onComplete)
    {
        return TryStartAction(duration, onComplete);
    }

    public bool StartReload(float duration, Action onComplete)
    {
        return TryStartAction(duration, onComplete);
    }

    public bool StartUse(float duration, Action onComplete)
    {
        if (!TryStartAction(duration, onComplete))
        {
            return false;
        }

        IngameUIManager.Instance.CloseInventoryForTimeAction();
        return true;
    }

    public bool StartInventory(float duration, Action onComplete)
    {
        return TryStartAction(duration, onComplete);
    }
    #endregion
}
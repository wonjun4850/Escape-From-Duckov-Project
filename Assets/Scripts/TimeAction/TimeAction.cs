using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;

public class TimeAction
{
    #region 내부 변수
    public event System.Action<float> OnProgress;
    public event System.Action OnComplete;
    public event System.Action OnCancel;
    private bool _isRunning = false;
    private CancellationTokenSource _cts;
    private CancellationToken _token;
    #endregion

    #region 프로퍼티
    public bool IsRunning => _isRunning;
    #endregion

    private async UniTaskVoid TimeActionAsync(float duration, CancellationToken token)
    {
        float timer = 0f;
        OnProgress?.Invoke(timer);

        try
        {
            while (timer < duration)
            {
                await UniTask.Yield(PlayerLoopTiming.Update, token);
                timer += Time.deltaTime;
                OnProgress?.Invoke(Mathf.Clamp01(timer/duration));
            }

            _isRunning = false;
            OnComplete?.Invoke();
        }

        catch (OperationCanceledException)
        {
            OnCancel?.Invoke();
        }

        finally
        {
            _isRunning = false;

            if (_cts != null)
            {
                _cts.Dispose();
                _cts = null;
            }
        }
    }

    #region 외부 호출 함수
    public void Start(float duration)
    {
        if (_isRunning)
        {
            return;
        }

        if (duration <= 0f)
        {
            return;
        }

        _cts = new CancellationTokenSource();
        _token = _cts.Token;

        _isRunning = true;
        TimeActionAsync(duration, _token).Forget();
    }

    public void Cancel()
    {
        if (_cts == null)
        {
            return;
        }

        if (!_isRunning)
        {
            return;
        }

        if (!_cts.IsCancellationRequested)
        {
            _cts.Cancel();
        }
    }
    #endregion
}
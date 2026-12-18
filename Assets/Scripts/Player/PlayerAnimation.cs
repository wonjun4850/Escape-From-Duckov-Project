using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAnimation : MonoBehaviour
{
    #region 인스펙터
    [SerializeField] private string _paramSpeed = "fSpeed";
    [SerializeField] private string _paramMoveX = "fMoveX";
    [SerializeField] private string _paramMoveY = "fMoveY";
    [SerializeField] private string _paramDodge = "tDodge";
    [SerializeField] private string _paramAttack = "tAttack";

    [SerializeField] private float _stepCoolDown = 0.2f;

    [Header("레이어 가중치 변환 속도")]
    [SerializeField] private float _swapSpeed = 5f;
    #endregion

    #region 내부 변수
    private Animator _anim;

    private int _hashSpeed;
    private int _hashMoveX;
    private int _hashMoveY;
    private int _hashDodge;
    private int _hashAttack;

    private float _lastEventTime;

    private float _targetLayerWeight;
    private int _handSlotIndex = -1;
    private float _nextTargetLayerWeight = -1f;

    public event System.Action<int> OnHandDown;
    private bool _isHandDownState;
    #endregion

    #region 프로퍼티
    public int HandSlotIndex => _handSlotIndex;
    #endregion

    private void Awake()
    {
        _anim = GetComponent<Animator>();

        if (_anim == null)
        {
            Debug.LogError("PlayerAnimation 애니메이터 컴포넌트 없음");
            return;
        }

        _hashSpeed = Animator.StringToHash(_paramSpeed);
        _hashMoveX = Animator.StringToHash(_paramMoveX);
        _hashMoveY = Animator.StringToHash(_paramMoveY);
        _hashDodge = Animator.StringToHash(_paramDodge);
        _hashAttack = Animator.StringToHash(_paramAttack);
    }

    private void Start()
    {
        if (QuickSlotManager.Instance != null)
        {
            QuickSlotManager.Instance.OnHighlightSlotChanged += HighlightSlotChanged;
            HighlightSlotChanged();
        }
    }

    private void OnDestroy()
    {
        if (QuickSlotManager.Instance != null)
        {
            QuickSlotManager.Instance.OnHighlightSlotChanged -= HighlightSlotChanged;
        }
    }

    void Update()
    {
        if (_anim == null)
        {
            return;
        }

        float current = _anim.GetLayerWeight(1);

        if (!_isHandDownState && Mathf.Approximately(current, 0f))
        {
            _isHandDownState = true;
            OnHandDown?.Invoke(_handSlotIndex);
        }

        if (Mathf.Approximately(current, _targetLayerWeight))
        {
            if (_nextTargetLayerWeight >= 0f)
            {
                _targetLayerWeight = _nextTargetLayerWeight;
                _nextTargetLayerWeight = -1f;
            }

            return;
        }

        current = Mathf.MoveTowards(current, _targetLayerWeight, _swapSpeed * Time.deltaTime);

        _anim.SetLayerWeight(1, current);
    }

    private void HighlightSlotChanged()
    {
        int index = QuickSlotManager.Instance.HighlightIndex;
        bool hasItemInHand = index >= 0;

        if (index == _handSlotIndex)
        {
            return;
        }

        if (hasItemInHand && !Mathf.Approximately(_anim.GetLayerWeight(1), 0f))
        {
            _targetLayerWeight = 0f;
            _nextTargetLayerWeight = 1f;
        }

        else
        {
            _targetLayerWeight = hasItemInHand ? 1f : 0f;
            _nextTargetLayerWeight = -1f;
        }

        _handSlotIndex = index;
        _isHandDownState = false;
    }

    #region 외부 호출 함수
    public void Move(float x, float y, float speed)
    {
        _anim.SetFloat(_hashMoveX, x, 0.1f, Time.deltaTime);
        _anim.SetFloat(_hashMoveY, y, 0.1f, Time.deltaTime);
        _anim.SetFloat(_hashSpeed, speed);
    }

    public void Dodge()
    {
        _anim.SetTrigger(_hashDodge);
    }

    public void Attack()
    {
        _anim.SetTrigger(_hashAttack);
    }
    #endregion

    #region 애니메이션 이벤트 함수
    public void PlayDodgeSound()
    {
        SoundManager.Instance.PlayRandomSFX("Dodge", 3);
    }

    public void PlayFootStepSound()
    {
        if (Time.time - _lastEventTime < _stepCoolDown) return;

        float moveX = _anim.GetFloat(_hashMoveX);
        float moveY = _anim.GetFloat(_hashMoveY);

        if (Mathf.Abs(moveX) < 0.1f && Mathf.Abs(moveY) < 0.1f) return;

        SoundManager.Instance.PlayRandomSFX("Player_FootStep", 5);

        _lastEventTime = Time.time;
    }
    #endregion
}
using System.Collections.Generic;
using UnityEngine;

public class Interaction : MonoBehaviour
{
    #region 인스펙터
    [Header("감지 범위 콜라이더 참조")]
    [SerializeField] private SphereCollider _detectionCollider;

    [Header("범위 설정")]
    [SerializeField] private float _detectionRange = 6f;
    [SerializeField] private float _interactionRange = 2f;
    #endregion

    #region 내부 변수
    private List<IInteractable> _nearbyTargets = new List<IInteractable>();
    private IInteractable _currentTarget = null;
    public event System.Action<IInteractable> OnCurrentTargetChanged;
    public event System.Action<IInteractable> OnInteractableEnter;
    public event System.Action<IInteractable> OnInteractableExit;
    public event System.Action<IInteractable> OnInteractableDestroyed;
    private Player _player;
    #endregion

    private void Awake()
    {
        if (_detectionCollider == null)
        {
            Debug.LogError("Detection Collider가 설정되지 않았습니다.");
            enabled = false;
            return;
        }

        _detectionCollider.radius = _detectionRange;
        _player = GetComponent<Player>();
    }

    private void Update()
    {
        UpdateCurrentInteractableTarget();   
    }

    private void UpdateCurrentInteractableTarget()
    {
        RemoveInvalidTargets();

        IInteractable nearestTarget = FindNearestTarget();

        if (nearestTarget == _currentTarget)
        {
            return;
        }

        _currentTarget = nearestTarget;
        OnCurrentTargetChanged?.Invoke(_currentTarget);
    }

    private void RemoveInvalidTargets()
    {
        for (int i = _nearbyTargets.Count - 1; i >= 0; i--)
        {
            IInteractable target = _nearbyTargets[i];

            if (target == null || target is MonoBehaviour targetMono && targetMono == null)
            {
                _nearbyTargets.RemoveAt(i);
                OnInteractableDestroyed?.Invoke(target);
            }
        }
    }

    private IInteractable FindNearestTarget()
    {
        float nearestDistance = float.MaxValue;
        IInteractable nearestTarget = null;

        Vector3 playerPosition = this.transform.position;

        foreach (var target in _nearbyTargets)
        {
            if (target is not MonoBehaviour targetMono)
            {
                continue;
            }

            float distance = Vector3.Distance(playerPosition, targetMono.transform.position);

            if (distance < nearestDistance && distance <= _interactionRange)
            {
                nearestDistance = distance;
                nearestTarget = target;
            }
        }

        return nearestTarget;
    }

    #region 외부 호출 함수
    public bool TryInteract()
    {
        if (_currentTarget == null)
        {
            return false;
        }

        if (_player == null)
        {
            Debug.LogError("Player 참조 Null");
            return false;
        }

        _currentTarget.Interact(_player);
        return true;
    }

    public bool ShouldOpenInventory()
    {
        if (_currentTarget == null)
        {
            return false;
        }

        return _currentTarget.ShouldOpenInventory;
    }
    #endregion

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent<IInteractable>(out var interactable))
        {
            return;
        }

        if (_nearbyTargets.Contains(interactable))
        {
            return;
        }

        _nearbyTargets.Add(interactable);
        OnInteractableEnter?.Invoke(interactable);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.TryGetComponent<IInteractable>(out var interactable))
        {
            return;
        }

        if (!_nearbyTargets.Contains(interactable))
        {
            return;
        }

        _nearbyTargets.Remove(interactable);
        OnInteractableExit?.Invoke(interactable);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, _detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, _interactionRange);
    }
}
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_InteractableMarker : MonoBehaviour
{
    #region 인스펙터
    [Header("마커 프리팹")]
    [SerializeField] private GameObject _markerPrefab;

    [Header("프리팹 생성 경로 설정")]
    [SerializeField] private Transform _parent;
    #endregion

    #region 내부 변수
    private Interaction _interaction;
    private Dictionary<IInteractable, InteractableMarker> _markers = new Dictionary<IInteractable, InteractableMarker>();
    #endregion

    private void OnDestroy()
    {
        UnBind();
    }

    private void UnBind()
    {
        if (_interaction != null)
        {
            _interaction.OnInteractableEnter -= InteractableEnter;
            _interaction.OnInteractableExit -= InteractableExit;
            _interaction.OnInteractableDestroyed -= InteractableDestroyed;
        }
    }

    private void InteractableEnter(IInteractable interactable)
    {
        if (_markers.ContainsKey(interactable))
        {
            return;
        }

        if (!(interactable is MonoBehaviour targetMono))
        {
            return;
        }

        GameObject markerObj = Instantiate(_markerPrefab, _parent);

        InteractableMarker marker = markerObj.GetComponent<InteractableMarker>();

        if (marker == null)
        {
            Destroy(markerObj);
            return;
        }

        marker.Init(targetMono.transform, out bool isSuccess);

        if (!isSuccess)
        {
            Destroy(markerObj);
            return;
        }

        if (interactable is LootContainer container)
        {
            if (container.IsSearched)
            {
                marker.InitSearchedState();
            }

            else
            {
                container.OnContainerSearched += marker.SetSearched;
            }
        }

        marker.PlayMarkerSequence();
        _markers.Add(interactable, marker);
    }

    private void InteractableExit(IInteractable interactable)
    {
        if (_markers.TryGetValue(interactable, out InteractableMarker marker))
        {
            if (interactable is LootContainer container)
            {
                container.OnContainerSearched -= marker.SetSearched;
            }

            _markers.Remove(interactable);

            if (marker == null)
            {
                return;
            }

            marker.ExitMarkerSequence();
        }
    }

    private void InteractableDestroyed(IInteractable interactable)
    {
        if (_markers.TryGetValue(interactable, out InteractableMarker marker))
        {
            _markers.Remove(interactable);

            if (marker == null)
            {
                return;
            }

            marker.RemoveImmediately();
        }
    }

    #region 외부 호출 함수
    public void Setup(Interaction interaction)
    {
        UnBind();

        _interaction = interaction;

        if (_interaction != null)
        {
            _interaction.OnInteractableEnter += InteractableEnter;
            _interaction.OnInteractableExit += InteractableExit;
            _interaction.OnInteractableDestroyed += InteractableDestroyed;
        }

        else
        {
            Debug.LogError("UI_InteractableMarker Interaction = null");
        }
    }
    #endregion
}
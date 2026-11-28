using UnityEngine;

[CreateAssetMenu(menuName = "Data (SO)/SearchTimeSettingSO", fileName = "SearchTimeSettingSO")]
public class SearchTimeSettingSO : ScriptableObject
{
    #region 인스펙터
    [Header("가격 별 서칭 소모 시간\n1초 구간")]
    [SerializeField] private int _1secondIntervalmaxValue;
    [Header("2초 구간")]
    [SerializeField] private int _2secondIntervalmaxValue;
    [Header("3초 구간")]
    [SerializeField] private int _3secondIntervalmaxValue;
    #endregion

    #region 외부 호출 함수
    public float GetSearchTime(int price)
    {
        if (0 < price && price <= _1secondIntervalmaxValue)
        {
            return 1f;
        }

        else if (_1secondIntervalmaxValue < price && price <= _2secondIntervalmaxValue)
        {
            return 2f;
        }

        else if (_2secondIntervalmaxValue < price && price <= _3secondIntervalmaxValue)
        {
            return 3f;
        }

        else if (_3secondIntervalmaxValue < price)
        {
            return 4f;
        }

        else
        {
            return 0f;
        }
    }
    #endregion
}
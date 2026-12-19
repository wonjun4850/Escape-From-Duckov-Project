using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    #region 인스펙터
    [Header("적 데이터 SO")]
    [SerializeField] private EnemyDataSO _enemyData;

    [Header("루트매니저 참조")]
    [SerializeField] private LootManager _lootManager;
    #endregion

    void Start()
    {
        Spawn();
    }

    private void Spawn()
    {
        if (_enemyData == null || _enemyData.EnemyPrefab == null)
        {
            Debug.LogError("EnemySpawner null 확인 필요");
            return;
        }

        GameObject enemyObj = Instantiate(_enemyData.EnemyPrefab, transform.position, transform.rotation);

        Enemy enemy = enemyObj.GetComponent<Enemy>();

        if (enemy != null)
        {
            enemy.Init(_enemyData, _lootManager);
        }
    }
}
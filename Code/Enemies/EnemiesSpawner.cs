using System;
using System.Collections;
using System.Collections.Generic;
using Blade.Effects;
using Code.Core.EventSystems;
using PmLib.Dependencies;
using PmLib.ObjectPool.Runtime;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

namespace Code.Enemies
{
    public class EnemiesSpawner : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO mapChannel;
        [SerializeField] private List<EnemyPoolBalanceData> enemyDatas;

        [SerializeField] private PoolingItemSO enemySpawnEffectItem;

        [Header("Counter")] [SerializeField] private int balanceCounter;
        [SerializeField] private int spawnMinCount;
        [SerializeField] private int spawnMaxCount;

        [Header("Spawn")] [SerializeField] private float spawnRange;
        [SerializeField] private Transform wayPointCollectorTrm;

        [Inject] private PoolManagerMono _poolM;
        private Dictionary<PoolingItemSO, int> _enemyBalanceDataDic;

        private void Awake()
        {
            _enemyBalanceDataDic = new Dictionary<PoolingItemSO, int>();

            mapChannel.AddListener<EnemySpawnEvent>(HandleEnemySpawn);

            enemyDatas.ForEach(data => _enemyBalanceDataDic.Add(data.enemyPool, data.balanceLevel));
        }

        private void OnDestroy()
        {
            mapChannel.RemoveListener<EnemySpawnEvent>(HandleEnemySpawn);
        }

        private void SpawnEnemies(Vector3Int spawnPos, int count)
        {
            StartCoroutine(SpawnCoroutine(spawnPos, count));
        }

        private IEnumerator SpawnCoroutine(Vector3Int spawnPos, int count)
        {
            List<Enemy> enemyList = new List<Enemy>();
            int curCount = 0;
            int balanceLevel = 0;

            int saveCounter1 = 0;
            while (count > curCount)
            {
                var spawnableList = GetSpawnableEnemies(balanceLevel);
                if(spawnableList.Count == 0) break;
                
                int enemyIndex = Random.Range(0, spawnableList.Count);
                var data = spawnableList[enemyIndex];
                
                balanceLevel += data.balanceLevel;

                var itemPool = data.enemyPool;

                var item = _poolM.Pop<Enemy>(itemPool);
                Vector3 newPos = GetMovablePosition(spawnPos);
                item.GetCompo<NavMovement>().Warp(newPos);
                item.AfterResetItem();

                var effect = _poolM.Pop<PoolingEffect>(enemySpawnEffectItem);
                effect.PlayVFX(newPos, Quaternion.identity);
                
                enemyList.Add(item);

                saveCounter1++;
                if (saveCounter1 > 10000)
                {
                    Debug.Log("이런1");
                    break;
                }

                curCount++;
                
                yield return new WaitForSeconds(0.1f);
            }

            var evt = MapEvents.CompleteCreateEnemyInRoom;
            evt.targetRoomPos = spawnPos;
            evt.roomEnemyList = enemyList;
            mapChannel.RaiseEvent(evt);
        }

        private void HandleEnemySpawn(EnemySpawnEvent evt)
        {
            int count = Random.Range(spawnMinCount, spawnMaxCount + 1);
            SpawnEnemies(evt.spawnPos, count);
        }

        private Vector3 GetMovablePosition(Vector3 centerPos)
        {
            float spawnX = Random.Range(centerPos.x - spawnRange, centerPos.x + spawnRange);
            float spawnZ = Random.Range(centerPos.z - spawnRange, centerPos.z + spawnRange);
            Vector3 newPos = new Vector3(spawnX, 0, spawnZ);
            
            if (NavMesh.SamplePosition(newPos, out NavMeshHit hit, 100f, NavMesh.AllAreas))
            {
                return hit.position;
            }
            
            return GetMovablePosition(centerPos);
        }

        private List<EnemyPoolBalanceData> GetSpawnableEnemies(int curBalance)
        {
            return enemyDatas.FindAll(e => e.balanceLevel <= balanceCounter - curBalance);
        }
    }

    [Serializable]
    public struct EnemyPoolBalanceData
    {
        public PoolingItemSO enemyPool;
        public int balanceLevel;
    }
}
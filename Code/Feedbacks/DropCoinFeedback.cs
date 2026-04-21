using Code.Core.CoinSystem;
using PmLib.ObjectPool.Runtime;
using UnityEngine;

namespace Code.Feedbacks
{
    public class DropCoinFeedback : Feedback
    {
        [SerializeField] private PoolingItemSO dropCoinItem;
        [SerializeField] private float dropRandOffset = 0.5f;
        [SerializeField] private float dropForce = 0.5f;
        [SerializeField] int maxDropCount = 3;
        
        [SerializeField] private PoolManagerSO poolM;


        public override void CreateFeedback()
        {
            int randCnt = Random.Range(1, maxDropCount + 1);
            
            for (int i = 0; i < randCnt; i++)
            {
                float x = Random.Range(-dropRandOffset, dropRandOffset);
                float z = Random.Range(-dropRandOffset, dropRandOffset);

                Vector3 randDir = new Vector3(x, 1, z);
            
                var effect = poolM.Pop(dropCoinItem) as CoinItem;
                
                effect.transform.position = transform.position + Vector3.up;
                effect.AddForce(randDir * dropForce);
            }
        }

        public override void StopFeedback()
        {
            
        }
    }
}
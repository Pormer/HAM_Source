using Code.Entities;
using UnityEngine;

namespace Code.Core.CoinSystem
{
    public class CoinCollector : MonoBehaviour, IEntityComponent
    {
        [SerializeField] private float collectFullPower;
        [SerializeField] private float radius;
        [SerializeField] private LayerMask wantCoinLayer;
        
        private Entity _entity;
        private Collider[] _colliders;
        
        public void Initialize(Entity entity)
        {
            _entity = entity;
            _colliders = new Collider[1];
        }

        private void LateUpdate()
        {
            CollectItem();
        }

        public void CollectItem()
        {
            int col = Physics.OverlapSphereNonAlloc(transform.position, radius, _colliders, wantCoinLayer);

            if (col == 0) return;
            if (_colliders[0].TryGetComponent(out CoinItem item))
            {
                item.Collect(_entity.transform, 1);
            }
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, radius);
            Gizmos.color = Color.white;
        }
    }
}
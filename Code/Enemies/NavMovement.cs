using Code.Combat;
using Code.Core.StatSystem;
using Code.Entities;
using DG.Tweening;
using UnityEngine;
using UnityEngine.AI;

namespace Code.Enemies
{
    public class NavMovement : MonoBehaviour, IEntityComponent, IAfterInitialize, IKnockBackable
    {
        [SerializeField] private NavMeshAgent agent;
        public NavMeshAgent Agent => agent;
        
        [SerializeField] private StatSO moveSpeedStat;

        [SerializeField] private float stopOffset = 0.08f;
        [SerializeField] private float rotateSpeed = 10f;

        private Entity _entity;
        private EntityStatCompo _statCompo;
        
        //도착 했는가
        public bool IsArrived => !agent.pathPending && agent.remainingDistance < agent.stoppingDistance + stopOffset; //멈췄는지 확인
        public float RemainDistance => agent.pathPending ? -1 : agent.remainingDistance;
        
        public void Initialize(Entity entity)
        {
            _entity = entity;
            _statCompo = entity.GetCompo<EntityStatCompo>();
        }

        public void AfterInitialize()
        {
            StatSO speedStat = _statCompo.GetStat(moveSpeedStat);
            Debug.Assert(speedStat != null, $"{moveSpeedStat.statName} stat could not found");
            
            speedStat.OnValueChanged += HandleMoveSpeedChange;
            //스피드 설정
            SetSpeed(speedStat.Value);
        }

        private void OnDestroy()
        {
            _entity.transform.DOKill();
            
            StatSO speedStat = _statCompo.GetStat(moveSpeedStat);
            Debug.Assert(speedStat != null, $"{moveSpeedStat.statName} stat could not found");
            
            speedStat.OnValueChanged -= HandleMoveSpeedChange;
        }

        private void Update()
        {
            if (agent.hasPath && agent.isStopped == false && agent.path.corners.Length > 0)
            {
                LookAtTarget(agent.steeringTarget);
            } 
        }
        
        /// <summary>
        /// 바라봐야할 최종 로테이션을 반환합니다.
        /// </summary>
        /// <param name="target">바라볼 목표지점을 넣습니다. y축은 무시</param>
        /// <param name="isSmooth">부드럽게 돌아갈 것인지 결정합니다.</param>
        /// <returns></returns>
        public Quaternion LookAtTarget(Vector3 target, bool isSmooth = true)
        {
            Vector3 direction = target - _entity.transform.position;
            direction.y = 0;
            Quaternion lookRotation = Quaternion.LookRotation(direction);

            if (isSmooth)
            {
                _entity.transform.rotation = Quaternion.Slerp(_entity.transform.rotation, 
                    lookRotation, Time.deltaTime * rotateSpeed);
            }
            else
            {
                _entity.transform.rotation = lookRotation;
            }

            return lookRotation;
        }

        public bool CalculatePath(Vector3 targetPos)
        {
            var path = new NavMeshPath(); 
            return agent.CalculatePath(targetPos, path) && path.status == NavMeshPathStatus.PathComplete;
        }
        
        public void Warp(Vector3 targetPos) => agent.Warp(targetPos);
        public void SetStop(bool isStop) => agent.isStopped = isStop;
        public void SetVelocity(Vector3 velocity) => agent.velocity = velocity;
        public void SetSpeed(float speed) => agent.speed = speed;
        public void SetDestination(Vector3 destination) => agent.SetDestination(destination);

        public void KnockBack(Vector3 force, float duration)
        {
            if (_entity.IsDead) return;
            
            SetStop(true);
            Vector3 destination = GetKnockBackEndPoint(force);
            
            Vector3 delta = destination - _entity.transform.position;
            float knockBackDuration = delta.magnitude * duration / force.magnitude;

            _entity.transform.DOMove(destination, knockBackDuration).SetEase(Ease.OutCirc)
                .OnComplete((() =>
                {
                    SetDestination(transform.position);
                    SetStop(false);
                }));
        }

        private Vector3 GetKnockBackEndPoint(Vector3 force)
        {
            Vector3 startPosition = _entity.transform.position + new Vector3(0, 0.5f);

            if (Physics.Raycast(startPosition, force.normalized, out RaycastHit hit, force.magnitude))
            {
                Vector3 hitPoint = hit.point;
                hitPoint.y = _entity.transform.position.y;
                return hitPoint;
            }
            
            return _entity.transform.position + force;
        }

        private void HandleMoveSpeedChange(StatSO stat, float currentValue, float previousValue)
        {
            SetSpeed(currentValue);
        }
    }
}
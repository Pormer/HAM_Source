using System;
using System.Collections.Generic;
using System.Linq;
using Code.Core.EventSystems;
using Code.Enemies;
using UnityEngine;

namespace Code.Maps
{
    public class Room : MonoBehaviour
    {
        [field: SerializeField] public RoomDoorType DoorType { get; private set; }

        [SerializeField] private GameEventChannelSO mapChannel;

        public bool IsCompleteRoom => _curLifeEnemyCount <= 0;
        public RoomEventType RoomType { get; set; }

        public int CurLifeEnemyCount
        {
            get => _curLifeEnemyCount;
            set
            {
                if (value <= 0)
                {
                    _enemyList.ForEach(e => e.OnDeathEvent.RemoveListener(DeathEnemyCount));

                    var evt = MapEvents.CompleteBattleClearEvent;
                    Vector3Int intPosition = Vector3Int.RoundToInt(transform.position);
                    evt.clearRoomPos = intPosition;
                    mapChannel.RaiseEvent(evt);
                }

                _curLifeEnemyCount = value;
            }
        }

        private int _curLifeEnemyCount = 100;
        private List<Enemy> _enemyList;

        [SerializeField] private Door topDoorObj;
        [SerializeField] private Door bottomDoorObj;
        [SerializeField] private Door leftDoorObj;
        [SerializeField] private Door rightDoorObj;

        private void Awake()
        {
            topDoorObj.OnCheckPlayerInRoomEvent += HandleRoomBattleStart;
            bottomDoorObj.OnCheckPlayerInRoomEvent += HandleRoomBattleStart;
            leftDoorObj.OnCheckPlayerInRoomEvent += HandleRoomBattleStart;
            rightDoorObj.OnCheckPlayerInRoomEvent += HandleRoomBattleStart;
        }

        private void OnDestroy()
        {
            if (_enemyList != null)
                _enemyList.ForEach(e => e.OnDeathEvent.RemoveListener(DeathEnemyCount));

            topDoorObj.OnCheckPlayerInRoomEvent -= HandleRoomBattleStart;
            bottomDoorObj.OnCheckPlayerInRoomEvent -= HandleRoomBattleStart;
            leftDoorObj.OnCheckPlayerInRoomEvent -= HandleRoomBattleStart;
            rightDoorObj.OnCheckPlayerInRoomEvent -= HandleRoomBattleStart;
        }

        private void HandleRoomBattleStart()
        {
            if (RoomType != RoomEventType.DEFAULT) return;
            if (IsCompleteRoom) return;

            var battleStartEvt = MapEvents.RoomBattleStartEvent;
            mapChannel.RaiseEvent(battleStartEvt);

            var spawnEvt = MapEvents.EnemySpawnEvent;

            Vector3Int intPosition = Vector3Int.RoundToInt(transform.position);
            spawnEvt.spawnPos = intPosition;
            mapChannel.RaiseEvent(spawnEvt);
        }

        public void SetMyEnemyCount(List<Enemy> myEnemyList)
        {
            _enemyList = myEnemyList;
            CurLifeEnemyCount = myEnemyList.Count;

            _enemyList.ForEach(e => e.OnDeathEvent.AddListener(DeathEnemyCount));
        }

        private void DeathEnemyCount()
        {
            CurLifeEnemyCount--;
        }

        private void OnValidate()
        {
            if (bottomDoorObj && topDoorObj && leftDoorObj && rightDoorObj)
            {
                SetDoor();
            }
        }

        private void SetDoor()
        {
            topDoorObj.gameObject.SetActive(DoorType.HasFlag(RoomDoorType.TOP));
            topDoorObj.ActiveDoor(!DoorType.HasFlag(RoomDoorType.TOP));
            bottomDoorObj.gameObject.SetActive(DoorType.HasFlag(RoomDoorType.BOTTOM));
            bottomDoorObj.ActiveDoor(!DoorType.HasFlag(RoomDoorType.BOTTOM));
            leftDoorObj.gameObject.SetActive(DoorType.HasFlag(RoomDoorType.LEFT));
            leftDoorObj.ActiveDoor(!DoorType.HasFlag(RoomDoorType.LEFT));
            rightDoorObj.gameObject.SetActive(DoorType.HasFlag(RoomDoorType.RIGHT));
            rightDoorObj.ActiveDoor(!DoorType.HasFlag(RoomDoorType.RIGHT));
        }
    }
}
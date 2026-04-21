using System;
using Code.Core.EventSystems;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Maps
{
    public class Door : MonoBehaviour
    {
        public UnityEvent OnOpenDoorEvent;
        
        public event Action OnCheckPlayerInRoomEvent;
        [SerializeField] private GameEventChannelSO mapChannel;
        [SerializeField] private GameObject notDoorObj;

        [SerializeField] private int offsetValue = 3;

        private bool _isRoomRock;

        private void Awake()
        {
            mapChannel.AddListener<RoomBattleStartEvent>(HandleBattleStart);
            mapChannel.AddListener<CompleteBattleClearEvent>(HandleCompleteBattle);

            _isRoomRock = false;
        }

        public void ActiveDoor(bool active)
        {
            notDoorObj.SetActive(active);
        }

        private void OpenNextRoom()
        {
            if (_isRoomRock) return;

            OnOpenDoorEvent?.Invoke();
            
            Vector3Int intForward = Vector3Int.RoundToInt(transform.forward);
            Vector3Int nextPos =  intForward * offsetValue;

            var evt = MapEvents.NextRoomMovementEvent;
            evt.nextRoomPos = nextPos;

            mapChannel.RaiseEvent(evt);

            OnCheckPlayerInRoomEvent?.Invoke();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.layer == LayerMask.NameToLayer("Player"))
            {
                OpenNextRoom();
            }
        }

        private void HandleBattleStart(RoomBattleStartEvent evt)
        {
            _isRoomRock = true;
        }

        private void HandleCompleteBattle(CompleteBattleClearEvent evt)
        {
            _isRoomRock = false;
        }
    }
}
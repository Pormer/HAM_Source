using System;
using System.Collections.Generic;
using Code.Core.EventSystems;
using UnityEngine;

namespace Code.Maps
{
    public class RoomClearManagement : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO mapChannel;

        private Dictionary<Vector3Int, Room> _roomDic;
        
        private void Awake()
        {
            mapChannel.AddListener<CompleteCreateRoomEvent>(HandleCreateRoom);
            mapChannel.AddListener<CompleteCreateEnemyInRoom>(HandleCompleteCreateEnemy);
        }

        private void OnDestroy()
        {
            mapChannel.RemoveListener<CompleteCreateRoomEvent>(HandleCreateRoom);
            mapChannel.RemoveListener<CompleteCreateEnemyInRoom>(HandleCompleteCreateEnemy);
        }

        private void HandleCreateRoom(CompleteCreateRoomEvent evt)
        {
            _roomDic = evt.roomDic;
        }
        
        private void HandleCompleteCreateEnemy(CompleteCreateEnemyInRoom evt)
        {
            _roomDic[evt.targetRoomPos].SetMyEnemyCount(evt.roomEnemyList);
        }
    }
}
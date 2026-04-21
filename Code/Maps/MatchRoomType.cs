using System;
using System.Collections.Generic;
using Code.Core.EventSystems;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Code.Maps
{
    public class MatchRoomType : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO mapChannel;

        [SerializeField] private Transform createDecoTrm;
        
        [Header("Deco section")]
        [SerializeField] private List<Transform> decoList;
        [SerializeField] private Transform storePrefab;
        [SerializeField] private Transform upgradePrefab;
        [SerializeField] private Transform startPrefab;
        [SerializeField] private Transform bossPrefab;

        private void Awake()
        {
            mapChannel.AddListener<CompleteCreateRoomEvent>(HandleCompleteCreateRoom);
        }

        private void OnDestroy()
        {
            mapChannel.RemoveListener<CompleteCreateRoomEvent>(HandleCompleteCreateRoom);
        }

        public void SetRoomDeco(Dictionary<Vector3Int, Room> roomDic)
        {
            foreach (var (pos, room) in roomDic)
            {
                switch (room.RoomType)
                {
                    case RoomEventType.DEFAULT:
                        int randIndex = Random.Range(0, decoList.Count);
                        InstantiateDeco(decoList[randIndex], pos);
                        break;
                    case RoomEventType.STORE:
                        InstantiateDeco(storePrefab, pos);
                        break;
                    case RoomEventType.UPGRADE:
                        InstantiateDeco(upgradePrefab, pos);
                        break;
                    case RoomEventType.START:
                        InstantiateDeco(startPrefab, pos);
                        break;
                    case RoomEventType.BOSS:
                        InstantiateDeco(bossPrefab, pos);
                        break;
                }
            }

            var evt = MapEvents.CompleteCreateDecoEvent;
            mapChannel.RaiseEvent(evt);
        }

        private void InstantiateDeco(Transform prefab, Vector3Int pos)
        {
            var item = Instantiate(prefab, pos, Quaternion.identity, createDecoTrm);
            item.gameObject.isStatic = true;
        }
        
        private void HandleCompleteCreateRoom(CompleteCreateRoomEvent evt)
        {
            SetRoomDeco(evt.roomDic);
        }
    }
}
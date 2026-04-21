using System.Collections.Generic;
using Code.Enemies;
using Code.Maps;
using UnityEngine;

namespace Code.Core.EventSystems
{
    public class MapEvents
    {
        public static readonly CompleteCreateRoomEvent CompleteCreateRoomEvent = new CompleteCreateRoomEvent();
        public static readonly CompleteCreateDecoEvent CompleteCreateDecoEvent = new CompleteCreateDecoEvent();
        public static readonly NextRoomMovementEvent NextRoomMovementEvent = new NextRoomMovementEvent();
        public static readonly EnemySpawnEvent EnemySpawnEvent = new EnemySpawnEvent();
        public static readonly RoomBattleStartEvent RoomBattleStartEvent = new RoomBattleStartEvent();
        public static readonly CompleteBattleClearEvent CompleteBattleClearEvent = new CompleteBattleClearEvent();
        public static readonly CompleteCreateEnemyInRoom CompleteCreateEnemyInRoom = new CompleteCreateEnemyInRoom();
    }

    public class CompleteCreateRoomEvent : GameEvent
    {
        public Dictionary<Vector3Int, Room> roomDic;
    }

    public class CompleteCreateDecoEvent : GameEvent
    {
    }

    public class NextRoomMovementEvent : GameEvent
    {
        public Vector3Int nextRoomPos;
    }

    public class EnemySpawnEvent : GameEvent
    {
        public Vector3Int spawnPos;
    }

    public class RoomBattleStartEvent : GameEvent
    {
        
    }

    public class CompleteBattleClearEvent : GameEvent
    {
        public Vector3Int clearRoomPos;
    }
    
    public class CompleteCreateEnemyInRoom : GameEvent
    {
        public Vector3Int targetRoomPos;
        public List<Enemy> roomEnemyList;
    }
}
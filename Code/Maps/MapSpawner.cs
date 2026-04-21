using System.Collections.Generic;
using System.Linq;
using Code.Core.EventSystems;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

namespace Code.Maps
{
    public class MapSpawner : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO gameChannel;
        [SerializeField] private GameEventChannelSO mapChannel;
        
        [SerializeField] private NavMeshSurface navSurface;
        [SerializeField] private List<Room> roomPrefabList;
        [SerializeField] private Transform spawnRoomParentTrm;

        [SerializeField] private Transform bossRoomTrm;

        [SerializeField, Range(6, 30)] private int wantRoomCount;
        [SerializeField] private int roomWidth;

        [SerializeField] private bool isAllWall;

        private Stack<Vector3Int> _mapStack;

        private Dictionary<Vector3Int, RoomDoorType> _roomDataDic;
        private Dictionary<Vector3Int, Room> _currentBuildRoomDic;
        private Dictionary<RoomDoorType, Room> _roomTypeToPrefabDic;

        private Vector3Int _startPos;

        private void Awake()
        {
            InitDic();
            gameChannel.AddListener<GameStartEvent>(HandleStartGame);
            mapChannel.AddListener<CompleteCreateDecoEvent>(HandleCompleteDeco);
        }

        private void InitDic()
        {
            _mapStack = new Stack<Vector3Int>();

            _roomDataDic = new Dictionary<Vector3Int, RoomDoorType>();
            _currentBuildRoomDic = new Dictionary<Vector3Int, Room>();
            _roomTypeToPrefabDic = new Dictionary<RoomDoorType, Room>();

            roomPrefabList.ForEach(r => _roomTypeToPrefabDic.Add(r.DoorType, r));
        }

        private void OnDestroy()
        {
            gameChannel.RemoveListener<GameStartEvent>(HandleStartGame);
            mapChannel.RemoveListener<CompleteCreateDecoEvent>(HandleCompleteDeco);
        }

        private void BuildRooms()
        {
            ClearAllDic();

            _roomDataDic.Add(_startPos, RoomDoorType.NONE);
            _mapStack.Push(_startPos);

            SetRoomPos();

            if (isAllWall)
            {
                List<Vector3Int> roomDataKeyList = _roomDataDic.Keys.ToList();
                for (int i = 0; i < roomDataKeyList.Count; i++)
                {
                    Vector3Int pos = roomDataKeyList[i];
                    _roomDataDic[pos] = GetAllRoomDoorType(pos);
                }
            }

            CreateRooms();

            bossRoomTrm.position = GetFarthestRoom().transform.position;
            SetRoomType();

            var evt = MapEvents.CompleteCreateRoomEvent;
            evt.roomDic = _currentBuildRoomDic;
            mapChannel.RaiseEvent(evt);
        }

        private void SetRoomPos() //방을 만들 위치 설정
        {
            int safetyCounter = 10000;
            while (_roomDataDic.Count < wantRoomCount && _mapStack.Count > 0)
            {
                Vector3Int currentPos = _mapStack.Peek();
                Vector3Int? nextPos = GetMakeRoomPos(currentPos);

                if (nextPos != null)
                {
                    if (!_roomDataDic.ContainsKey(nextPos.Value))
                    {
                        _roomDataDic.Add(nextPos.Value, RoomDoorType.NONE);
                    }

                    _mapStack.Push(nextPos.Value);

                    _roomDataDic[currentPos] |= GetRoomDoorType(((Vector3)(nextPos.Value - currentPos)).normalized);
                    _roomDataDic[nextPos.Value] |= GetRoomDoorType(((Vector3)(currentPos - nextPos.Value)).normalized);
                }
                else
                {
                    _mapStack.Pop();
                }

                safetyCounter--;
                if (safetyCounter <= 0)
                {
                    Debug.LogError("SetRoomPos(): Too many iterations, possible infinite loop.");
                }
            }
        }

        private void CreateRooms() //실제 문 위치 타입에 맞게 방 생성
        {
            foreach (var (pos, type) in _roomDataDic)
            {
                if (type == RoomDoorType.NONE) continue;

                if (!_currentBuildRoomDic.ContainsKey(pos))
                {
                    var prefab = _roomTypeToPrefabDic[type];
                    Room item = InstantiateRoom(prefab, pos);
                    
                    Vector3Int intPosition = Vector3Int.RoundToInt(item.transform.position);
                    _currentBuildRoomDic.Add(intPosition, item);
                }
            }
        }

        private Vector3Int? GetMakeRoomPos(Vector3Int pos) // 다음 방의 위치선택
        {
            var directions = new List<Vector3>
            {
                Vector3.forward,
                Vector3.back,
                Vector3.left,
                Vector3.right
            }.OrderBy(v => Random.value).ToList();

            Vector3Int intNewDir = Vector3Int.RoundToInt(directions[0]);
            Vector3Int newDir = pos + intNewDir * roomWidth;
            return newDir;
        }

        private void SetRoomType()
        {
            var storeIndex = Random.Range(1, _currentBuildRoomDic.Count - 1);
            var upgradeIndex = Random.Range(1, _currentBuildRoomDic.Count - 1);
            
            if(storeIndex == upgradeIndex)
            {
                SetRoomType();
                return;
            }
            
            foreach (var (pos, room) in _currentBuildRoomDic)
            {
                if(_currentBuildRoomDic[pos].RoomType != RoomEventType.BOSS)
                    _currentBuildRoomDic[pos].RoomType = RoomEventType.DEFAULT;
            }

            Vector3Int startRoomPos =  _currentBuildRoomDic.Keys.ToList()[0];
            Vector3Int storePos =  _currentBuildRoomDic.Keys.ToList()[storeIndex];
            Vector3Int upgradePos =  _currentBuildRoomDic.Keys.ToList()[upgradeIndex];

            _currentBuildRoomDic[startRoomPos].RoomType = RoomEventType.START;
            _currentBuildRoomDic[storePos].RoomType = RoomEventType.STORE;
            _currentBuildRoomDic[upgradePos].RoomType = RoomEventType.UPGRADE;
        }

        private RoomDoorType GetRoomDoorType(Vector3 dir) //방이 있는 위치의 문 생성
        {
            if (dir == Vector3.forward) return RoomDoorType.TOP;
            if (dir == Vector3.back) return RoomDoorType.BOTTOM;
            if (dir == Vector3.left) return RoomDoorType.LEFT;
            if (dir == Vector3.right) return RoomDoorType.RIGHT;

            return RoomDoorType.NONE;
        }

        private RoomDoorType GetAllRoomDoorType(Vector3Int pos) //현재 위치를 중심으로 열수 있는 문 모두 개방
        {
            RoomDoorType mask = RoomDoorType.NONE;

            if (_roomDataDic.ContainsKey(pos + Vector3Int.forward * roomWidth)) mask |= RoomDoorType.TOP;
            if (_roomDataDic.ContainsKey(pos + Vector3Int.back * roomWidth)) mask |= RoomDoorType.BOTTOM;
            if (_roomDataDic.ContainsKey(pos + Vector3Int.right * roomWidth)) mask |= RoomDoorType.RIGHT;
            if (_roomDataDic.ContainsKey(pos + Vector3Int.left * roomWidth)) mask |= RoomDoorType.LEFT;

            return mask;
        }

        public Room GetFarthestRoom() // 가장 먼 방 가져오기
        {
            int lastIndex = _currentBuildRoomDic.Count - 1;
            Vector3Int lastPos = _currentBuildRoomDic.Keys.ToList()[lastIndex];

            Room lastRoom = _currentBuildRoomDic[lastPos];
            lastRoom.RoomType = RoomEventType.BOSS;
            return lastRoom;

            /*return _currentBuildRoomDic
                .OrderByDescending(kvp => Vector3.Distance(startPos, kvp.Key))
                .FirstOrDefault()
                .Value;*/
        }

        private Room InstantiateRoom(Room prefab, Vector3 pos)
        {
            Room room = Instantiate(prefab, pos, Quaternion.identity, spawnRoomParentTrm);
            room.gameObject.isStatic = true;
            return room;
        }

        private void HandleStartGame(GameStartEvent evt)
        {
            _startPos = evt.startPos;
            BuildRooms();
        }
        
        private void HandleCompleteDeco(CompleteCreateDecoEvent evt)
        {
            NavMesh.RemoveAllNavMeshData();
            navSurface.BuildNavMesh();
        }

        public void ClearAllDic()
        {
            if (_mapStack != null)
                _mapStack.Clear();
            if (_roomDataDic != null)
                _roomDataDic.Clear();
            if (_currentBuildRoomDic != null)
                _currentBuildRoomDic.Clear();
        }

        private void TestDestroyAllRoom()
        {
            foreach (Transform child in spawnRoomParentTrm)
            {
                DestroyImmediate(child.gameObject);
            }

            if (spawnRoomParentTrm.childCount > 0)
            {
                TestDestroyAllRoom();
            }
        }

        [ContextMenu("Test Build Map")]
        private void TestBuildMap()
        {
            InitDic();
            TestDestroyAllRoom();
            ClearAllDic();
            BuildRooms();
        }

        [ContextMenu("Test Clear Map")]
        private void TestClearMap()
        {
            TestDestroyAllRoom();
            ClearAllDic();
        }
    }
}
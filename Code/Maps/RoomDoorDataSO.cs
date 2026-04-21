using System;
using UnityEngine;

namespace Code.Maps
{
    [CreateAssetMenu(fileName = "RoomDoorData", menuName = "SO/Maps/RoomDoorData", order = 0)]
    public class RoomDoorDataSO : ScriptableObject
    {
        [Header("Open door")]
        public bool isTop;
        public bool isBottom;
        public bool isRight;
        public bool isLeft;

        public RoomDoorType myDoorType;

        private void OnValidate()
        {
            myDoorType = RoomDoorType.NONE;

            if (isTop) myDoorType |= RoomDoorType.TOP;
            if (isBottom) myDoorType |= RoomDoorType.BOTTOM;
            if (isLeft) myDoorType |= RoomDoorType.LEFT;
            if (isRight) myDoorType |= RoomDoorType.RIGHT;
        }
    }
}
namespace Code.Maps
{
    //문 있는 위치
    [System.Flags]
    public enum RoomDoorType : uint
    {
        NONE = 0,
        TOP = 1 << 0,     // 1
        BOTTOM = 1 << 1,  // 2
        LEFT = 1 << 2,    // 4
        RIGHT = 1 << 3,   // 8
        END = 1 << 10     //End
    }
}
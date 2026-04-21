using Unity.Behavior;

namespace Code.Enemies
{
    [BlackboardEnum]
    public enum EnemyStateType
    {
        IDLE = 1, PATROL = 2, CHASE = 3, ATTACK = 4, DIZZY = 6, HIT = 7, DEAD = 8, VICTORY = 9
    }
}
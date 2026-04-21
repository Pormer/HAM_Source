using UnityEngine;

namespace Code.Core.EventSystems
{
    public class GameEvents
    {
        public static readonly GameStartEvent GameStartEvent = new GameStartEvent();
        public static readonly PlayerHealthChangedEvent PlayerHealthChangedEvent = new PlayerHealthChangedEvent();
        public static readonly ResetValueEvent ResetValueEvent = new ResetValueEvent();
        public static readonly GameClearEvent GameClearEvent = new GameClearEvent();
        public static readonly GameOverEvent GameOverEvent = new GameOverEvent();
    }

    public class GameStartEvent : GameEvent
    {
        public Vector3Int startPos;
    }
    
    public class ResetValueEvent : GameEvent
    {
    }

    public class GameClearEvent : GameEvent
    {
    }
    
    public class GameOverEvent : GameEvent
    {
    }

    public class PlayerHealthChangedEvent : GameEvent
    {
        public int currentHealth;
    }
}
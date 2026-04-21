namespace Code.Core.EventSystems
{
    public class SceneEvents
    {
        public static readonly SceneLoadEvent SceneLoadEvent = new SceneLoadEvent();
    }
    
    public class SceneLoadEvent : GameEvent
    {
        public string sceneName;
    }
}
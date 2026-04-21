using Code.Core.EventSystems;
using UnityEngine;

namespace Code.UI
{
    public class TitleMainUI : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO sceneChannel;

        public void OnStartGame()
        {
            var evt = SceneEvents.SceneLoadEvent;
            evt.sceneName = "InGame";
            if (Application.isMobilePlatform)
                evt.sceneName += "M";
            sceneChannel.RaiseEvent(evt);
        }

        public void OnExit()
        {
            Application.Quit();
        }
    }
}
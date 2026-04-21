using Code.Core.EventSystems;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI
{
    public class GameClearUI : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO gameChannel;
        [SerializeField] private GameEventChannelSO sceneChannel;
        
        [SerializeField] private Image gameClearPanel;
        [SerializeField] private Transform endPointTrm;
        
        private void Awake()
        {
            gameChannel.AddListener<GameClearEvent>(HandleGameClearEvent);
            
            gameClearPanel.transform.localScale = Vector3.zero;
            gameClearPanel.gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            gameChannel.RemoveListener<GameClearEvent>(HandleGameClearEvent);
        }

        private void HandleGameClearEvent(GameClearEvent evt)
        {
            gameClearPanel.gameObject.SetActive(true);
            gameClearPanel.transform.DOScale(1, 1).SetEase(Ease.OutQuart).SetUpdate(true);
        }
        
        public void OnGotoInGame()
        {
            var evt = SceneEvents.SceneLoadEvent;
            evt.sceneName = "InGame";
            if (Application.isMobilePlatform)
                evt.sceneName += "M";
            sceneChannel.RaiseEvent(evt);
        }   

        public void OnGotoTitle()
        {
            var evt = SceneEvents.SceneLoadEvent;
            evt.sceneName = "Title";
            sceneChannel.RaiseEvent(evt);
        }   
        
        public void OnExit()
        {
            Application.Quit();
        }
    }
}
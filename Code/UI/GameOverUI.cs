using System;
using Code.Core.EventSystems;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Code.UI
{
    public class GameOverUI : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO gameChannel;
        [SerializeField] private GameEventChannelSO sceneChannel;
        
        [SerializeField] private Image gameOverPanel;
        [SerializeField] private Transform endPointTrm;
        
        private void Awake()
        {
            gameChannel.AddListener<GameOverEvent>(HandleGameOverEvent);
            
            gameOverPanel.gameObject.SetActive(false);
        }

        private void OnDestroy()
        {
            gameChannel.RemoveListener<GameOverEvent>(HandleGameOverEvent);
        }

        private void HandleGameOverEvent(GameOverEvent evt1)
        {
            gameOverPanel.gameObject.SetActive(true);
            gameOverPanel.transform.DOMove(endPointTrm.position, 1).SetEase(Ease.OutBounce).SetUpdate(true);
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
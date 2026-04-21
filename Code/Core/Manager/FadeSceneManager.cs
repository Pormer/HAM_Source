using System.Collections.Generic;
using Code.Core.EventSystems;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Code.Core.Manager
{
    public class FadeSceneManager : MonoBehaviour
    {
        [SerializeField] private GameEventChannelSO sceneChannel;
        
        [SerializeField] List<GameEventChannelSO> gameEventChannels;
        [SerializeField] private Image fadePanel;

        private void Awake()
        {
            sceneChannel.AddListener<SceneLoadEvent>(HandleSceneLoadEvent);
        }

        private void HandleSceneLoadEvent(SceneLoadEvent evt)
        {
            fadePanel.DOFade(1, 1f).SetUpdate(true).OnComplete(() =>
            {
                gameEventChannels.ForEach(e => e.Clear());
                
                Time.timeScale = 1;
                DOTween.KillAll();
                SceneManager.LoadScene(evt.sceneName);
            });
        }

        public void GameStartFade()
        {
            fadePanel.DOFade(0, 1.5f).SetUpdate(true);
        }
    }
}
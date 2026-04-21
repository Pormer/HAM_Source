using System;
using Code.Core.EventSystems;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

namespace Code.Maps
{
    public class SceneWarper : MonoBehaviour
    {
        public UnityEvent OnMove;
        [SerializeField] private GameEventChannelSO sceneChannel;
        [SerializeField] private InputReaderSO inputReader;
        [SerializeField] string sceneName;

        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.layer == LayerMask.NameToLayer("Player"))
            {
                OnMove?.Invoke();
                inputReader.ClearInput();
                
                var evt = SceneEvents.SceneLoadEvent;
                evt.sceneName = sceneName;
                sceneChannel.RaiseEvent(evt);
            }
        }
    }
}
using System;
using Code.Core.EventSystems;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Core.Manager
{
    public class GameManager : MonoBehaviour
    {
        public UnityEvent OnGameStart;
        public UnityEvent OnResetValue;
        
        public UnityEvent OnGameClearEvent;
        public UnityEvent OnGameOverEvent;
        
        [SerializeField] private GameEventChannelSO gameChannel;
        [SerializeField] private Transform startPointTrm;

        [SerializeField, Range(30, 120)] private int frameValue = 60;

        private void Awake()
        {
            gameChannel.AddListener<GameClearEvent>(HandleGameClearEvent);
            gameChannel.AddListener<GameOverEvent>(HandleGameOverEvent);
            
            Application.targetFrameRate = frameValue;
        }

        private void Start()
        {
            OnResetValue?.Invoke();
            
            var startEvt = GameEvents.GameStartEvent;
            Vector3Int startPos = Vector3Int.RoundToInt(startPointTrm.position);
            startEvt.startPos = startPos;
            gameChannel.RaiseEvent(startEvt);
            
            OnGameStart?.Invoke();
        }
        
        private void HandleGameOverEvent(GameOverEvent evt)
        {
            OnGameOverEvent?.Invoke();
        }

        private void HandleGameClearEvent(GameClearEvent evt)
        {
            OnGameClearEvent?.Invoke();
        }
    }
}
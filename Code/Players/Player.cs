using System;
using System.Collections.Generic;
using Code.Combat;
using Code.Core.EventSystems;
using Code.Entities;
using Code.FSM;
using PmLib.Dependencies;
using UnityEngine;

namespace Code.Players
{
    public class Player : Entity, IDependencyProvider
    {
        [field: SerializeField] public GameEventChannelSO GameChannel { get; private set; }
        [field: SerializeField] public GameEventChannelSO MapChannel { get; private set; }

        [field: SerializeField] public InputReaderSO InputReader { get; private set; }

        [Provide]
        public Player ProvPlayer() => this;

        [SerializeField] private List<EntityStateDataSO> stateDataList;

        private EntityStateMachine _stateMachine;

        protected override void Awake()
        {
            base.Awake();

            _stateMachine = new EntityStateMachine(this, stateDataList);
            MapChannel.AddListener<NextRoomMovementEvent>(HandleNextRoomMovement);
        }

        private void Start()
        {
            InputReader.ClearInput();
            InputReader.EnablePlayerInput(true);
            ChangeState("IDLE");
        }

        private void OnDestroy()
        {
            MapChannel.RemoveListener<NextRoomMovementEvent>(HandleNextRoomMovement);
        }

        private void Update()
        {
            _stateMachine?.StateMachineUpdate();
        }

        public void ChangeState(string stateName)
        {
            _stateMachine?.ChangeState(stateName);
        }

        private void HandleNextRoomMovement(NextRoomMovementEvent evt)
        {
            GetCompo<PlayerMover>().CanMovement = false;
            transform.position += evt.nextRoomPos;
            GetCompo<PlayerMover>().CanMovement = true;
        }
    }
}
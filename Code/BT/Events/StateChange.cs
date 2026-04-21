using Code.Enemies;
using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;

#if UNITY_EDITOR
[CreateAssetMenu(menuName = "Behavior/Event Channels/StateChannel")]
#endif
[Serializable, GeneratePropertyBag]
[EventChannelDescription(name: "StateChannel", message: "change state to [wantState]", category: "Events", id: "3ecaeb5198b325bd3fbde90f2e9775a4")]
public sealed partial class StateChange : EventChannel<EnemyStateType> { }


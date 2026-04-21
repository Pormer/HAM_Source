using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;

#if UNITY_EDITOR
[CreateAssetMenu(menuName = "Behavior/Event Channels/BossStateChange")]
#endif
[Serializable, GeneratePropertyBag]
[EventChannelDescription(name: "BossStateChange", message: "Change boss state to [CurrentState]", category: "Events", id: "bbfb319577c2bbf08bc4ed6e4e414b73")]
public sealed partial class BossStateChange : EventChannel<BossStateType> { }


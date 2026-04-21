using System;
using Unity.Behavior;
using UnityEngine;
using Unity.Properties;

#if UNITY_EDITOR
[CreateAssetMenu(menuName = "Behavior/Event Channels/AnimationChange")]
#endif
[Serializable, GeneratePropertyBag]
[EventChannelDescription(name: "AnimationChange", message: "change to [nextAnimaName]", category: "Events", id: "ce52c5b047f9af2a2ec1dadcdc20ba5f")]
public sealed partial class AnimationChange : EventChannel<string> { }


using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Fofanius.Tool.Timeline.EventTrack
{
    // TODO: add event wrapper and add options start/end events + maybe intermediate (t: 0:1) events
    public class EventClip : PlayableAsset, ITimelineClipAsset
    {
        public bool TriggerInEditMode;
        public bool NotifyInEditMode = true;
        public MethodSignature MethodSignature;
        public SerializedArguments SerializedArguments;
        public float TriggerNormalizedPosition;
        public EventInvocationStrategy Strategy;

        public ClipCaps clipCaps => ClipCaps.None;

        public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
        {
            var playable = ScriptPlayable<EventBehaviour>.Create(graph);
            var behaviour = playable.GetBehaviour();

            behaviour.TriggerInEditMode = TriggerInEditMode;
            behaviour.LogInEditMode = NotifyInEditMode;
            behaviour.MethodSignature = MethodSignature;
            behaviour.SerializedArguments = SerializedArguments;
            behaviour.TriggerNormalizedPosition = TriggerNormalizedPosition;
            behaviour.Strategy = Strategy;

            return playable;
        }
    }
}
using UnityEditor;
using UnityEngine;
using UnityEngine.Playables;

namespace Fofanius.Tool.Timeline.EventTrack
{
    public class EventTrackMixer : PlayableBehaviour
    {
        public double[] ClipStartTimes;

        private double _previousTimelineTime;

        public override void OnGraphStart(Playable playable)
        {
            base.OnGraphStart(playable);
            _previousTimelineTime = -1;
        }

        public override void ProcessFrame(Playable playable, FrameData info, object playerData)
        {
            base.ProcessFrame(playable, info, playerData);

            var timelineTime = playable.GetTime();

            if (_previousTimelineTime < 0)
            {
                _previousTimelineTime = timelineTime;
                return;
            }

            var count = playable.GetInputCount();
            var resolver = playable.GetGraph().GetResolver();

            for (int i = 0; i < count; i++)
            {
                var clip = (ScriptPlayable<EventBehaviour>)playable.GetInput(i);
                var behaviour = clip.GetBehaviour();

                HandleEventTriggering(behaviour, ClipStartTimes[i], timelineTime, resolver);
            }

            _previousTimelineTime = timelineTime;
        }

        private void HandleEventTriggering(EventBehaviour behaviour, double behaviourStartTime, double timelineTime, IExposedPropertyTable resolver)
        {
            if (!behaviour.TriggerInEditMode && !behaviour.LogInEditMode && !Application.isPlaying) return;

            var shouldBeTriggered = _previousTimelineTime < behaviourStartTime && behaviourStartTime <= timelineTime; 
            if (!shouldBeTriggered) return;

            if (!Application.isPlaying && behaviour.LogInEditMode)
            {
                Debug.Log($"[Event Track] Triggering: {behaviour.MethodSignature?.ToLabel() ?? "NULL"}", resolver as UnityEngine.Object);
            }

            if (Application.isPlaying || !Application.isPlaying && behaviour.TriggerInEditMode)
            {
                behaviour.MethodSignature?.Invoke(behaviour.SerializedArguments, resolver);
            }
        }
    }
}
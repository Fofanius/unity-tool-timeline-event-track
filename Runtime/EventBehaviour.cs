using UnityEngine.Playables;

namespace Fofanius.Tool.Timeline.EventTrack
{
    public class EventBehaviour : PlayableBehaviour
    {
        public bool TriggerInEditMode;
        public bool LogInEditMode;

        public float TriggerNormalizedPosition;
        public EventInvocationStrategy Strategy;

        public MethodSignature MethodSignature;
        public SerializedArguments SerializedArguments;
    }
}
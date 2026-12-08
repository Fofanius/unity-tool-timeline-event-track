using System;
using System.ComponentModel;
using System.Linq;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Fofanius.Tool.Timeline.EventTrack
{
    [Serializable]
    [TrackClipType(typeof(EventClip))]
    [TrackColor(0.9f, 0.1f, 0.1f)]
    [DisplayName("Fofanius Tracks/Event Track")]
    public class EventTrack : TrackAsset
    {
        public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
        {
            var mixer = ScriptPlayable<EventTrackMixer>.Create(graph, inputCount);
            var behaviour = mixer.GetBehaviour();

            behaviour.ClipStartTimes = GetClips().Select(x => new ClipTiming(x.start, x.end)).ToArray();

            return mixer;
        }
    }
}
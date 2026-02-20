using UnityEditor.Timeline;
using UnityEngine;
using UnityEngine.Timeline;

namespace Fofanius.Tool.Timeline.EventTrack.Editor
{
    [CustomTimelineEditor(typeof(EventTrack))]
    public class EventTrackEditor : TrackEditor
    {
        public override TrackDrawOptions GetTrackOptions(TrackAsset track, Object binding)
        {
            var options = base.GetTrackOptions(track, binding);
            options.icon = EditorMediaTool.EventIcon;
            return options;
        }
    }
}
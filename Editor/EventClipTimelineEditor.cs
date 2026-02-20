using UnityEditor.Timeline;
using UnityEngine.Timeline;

namespace Fofanius.Tool.Timeline.EventTrack.Editor
{
    [CustomTimelineEditor(typeof(EventClip))]
    public class EventClipTimelineEditor : ClipEditor
    {
        public override ClipDrawOptions GetClipOptions(TimelineClip clip)
        {
            var clipOptions = base.GetClipOptions(clip);
            clipOptions.icons = EditorMediaTool.ClipIcon;

            var eventClip = clip.asset as EventClip;
            var director = TimelineEditor.inspectedDirector;
            if (!eventClip || !director) return clipOptions;

            var methodSignature = eventClip.MethodSignature;

            if (methodSignature?.HasValue == true)
            {
                clipOptions.tooltip = methodSignature.ToLabel();
            }
            else
            {
                clipOptions.errorText = "EMPTY";
            }

            return clipOptions;
        }

        public override void OnClipChanged(TimelineClip clip)
        {
            var eventClip = clip.asset as EventClip;
            var director = TimelineEditor.inspectedDirector;

            if (!eventClip || !director) return;

            var target = eventClip.MethodSignature.Target.Resolve(director);
            clip.displayName = target ? target.name : "NULL";
        }
    }
}
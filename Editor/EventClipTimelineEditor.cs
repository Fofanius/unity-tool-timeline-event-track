using UnityEditor;
using UnityEditor.Timeline;
using UnityEngine;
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

        public override void DrawBackground(TimelineClip clip, ClipBackgroundRegion region)
        {
            base.DrawBackground(clip, region);

            var eventClip = clip.asset as EventClip;
            if (!eventClip || eventClip.Strategy != EventInvocationStrategy.NormalizedPosition) return;

            const float handleWidth = 2f;
            var handleColor = new Color(0.73f, 0.75f, 0.16f);

            var rect = region.position;
            var space = rect.width - handleWidth;
            rect.width = handleWidth;
            rect.x += Mathf.Lerp(0, space, eventClip.TriggerNormalizedPosition);

            EditorGUI.DrawRect(rect, handleColor);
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
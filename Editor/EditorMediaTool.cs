using System.Collections.Generic;
using UnityEngine;

namespace Fofanius.Tool.Timeline.EventTrack.Editor
{
    public static class EditorMediaTool
    {
        private static Texture2D _eventIcon;

        public static Texture2D EventIcon
        {
            get
            {
                if (!_eventIcon)
                {
                    _eventIcon = Resources.Load<Texture2D>("Icons/fofanius.tool.timeline.event-track");
                }
                
                return _eventIcon;
            }
        }
        
        public static IEnumerable<Texture2D> ClipIcon
        {
            get
            {
                yield return EventIcon;
            }
        }
    }
}
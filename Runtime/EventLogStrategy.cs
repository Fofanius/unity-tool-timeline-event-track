using System;

namespace Fofanius.Tool.Timeline.EventTrack
{
    [Flags]
    public enum EventLogStrategy
    {
        None,
        LogInvocationInRuntime = 1 << 0,
        LogInvocationInEditor = 1 << 1,
    }
}
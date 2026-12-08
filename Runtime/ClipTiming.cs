namespace Fofanius.Tool.Timeline.EventTrack
{
    public struct ClipTiming
    {
        public double Start;
        public double End;

        public ClipTiming(double start, double end)
        {
            Start = start;
            End = end;
        }

        public double Lerp(double t)
        {
            return Start + t * (End - Start);
        }

        public bool Contains(double t)
        {
            return Start <= t && t <= End;
        }
    }
}
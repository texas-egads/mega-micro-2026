using System;

namespace TeamTen
{
    [Serializable]
    public class BeatmapData
    {
        public int[] timeSignature;
        public BeatEvent[] events;
    }
}


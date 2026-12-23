using System;
using UnityEngine;

namespace TeamTen
{
    [Serializable]
    public class BeatEvent
    {
        public float beat; // can be fractional like 4.5
        public string type; // cue or input
    }
}

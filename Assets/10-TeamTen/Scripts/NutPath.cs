using UnityEngine;

namespace TeamTen
{
    public class NutPath : MonoBehaviour
    {
        // passed in by spawner
        private Conductor conductor;
        private Transform[] bounceLocation; // bounce locations, [0] is the spawn point
        private float beatsPerHop = 1f; // how many beat each hop takes
        private float startBeat; // which beat it will leave bounceLocation[0]


        [Header("Motion")]
        [SerializeField] private float arcHeight = 2f;
        [SerializeField] private float spinPerHop = 360f; // degrees

        private Vector3[] landPos; // world position of landing
        private float[] landBeat; // beat to arrive on
        private int cursor; // index of the landing we're flying toward

        public void Init(Conductor c, Transform[] path, float hopBeats, float firstHopBeat)
        {
            conductor = c;
            bounceLocation = path;
            beatsPerHop = hopBeats;
            startBeat = firstHopBeat;

            // spawn sitting on the first point, so it never flashes at the prefab's position
            transform.position = bounceLocation[0].position;
        }
        void LateUpdate()
        {
            if (conductor == null || conductor.secPerBeat <= 0 ||
                bounceLocation == null || bounceLocation.Length < 2) return;

            // song position in beats, then in hops since THIS nut's takeoff
            double songBeat = conductor.songPosition / conductor.secPerBeat;
            double hopPos = (songBeat - startBeat) / beatsPerHop;

            // not its turn yet: wait on the first point
            if (hopPos < 0)
            {
                transform.position = bounceLocation[0].position;
                return;
            }

            int hop = (int)hopPos;           // whole hops completed
            float t = (float)(hopPos - hop); // progress inside this hop, 0 to 1

            // out of hops: rest on the last point
            if (hop >= bounceLocation.Length - 1)
            {
                transform.position = bounceLocation[bounceLocation.Length - 1].position;
                return;
            }

            // hop 0 goes point 0 -> 1, hop 1 goes point 1 -> 2, and so on
            Vector3 pos = Vector3.Lerp(bounceLocation[hop].position, bounceLocation[hop + 1].position, t);
            pos.y += Mathf.Sin(t * Mathf.PI) * arcHeight;
            transform.position = pos;

            // spin continuously across hops
            transform.rotation = Quaternion.Euler(0, 0, (float)(hopPos * spinPerHop));
        }
    }
}
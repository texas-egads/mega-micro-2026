using System.Collections.Generic;
using UnityEngine;

namespace TeamTen
{
    public class NutSpawner : MonoBehaviour
    {
        [SerializeField] private Conductor conductor;
        [SerializeField] private TextAsset beatmapJson;
        [SerializeField] private NutPath nutPrefab;

        [Header("Path (the nut spawns on [0] and lands on the last point for the input)")]
        [SerializeField] private Transform[] bounceLocation;
        [SerializeField] private Transform exitLocation; // optional: one extra hop after the input
        [SerializeField, Min(0.01f)] private float beatsPerHop = 1f;

        // one nut per input event, in chart order (Nuts[2] belongs to the third input)
        public NutPath[] Nuts { get; private set; }

        void Start()
        {
            if (bounceLocation == null || bounceLocation.Length < 2)
            {
                Nuts = new NutPath[0];
                return;
            }

            // the path the nut actually flies: bounce points, then the exit if there is one
            Transform[] path;
            if (exitLocation != null)
            {
                path = new Transform[bounceLocation.Length + 1];
                System.Array.Copy(bounceLocation, path, bounceLocation.Length);
                path[path.Length - 1] = exitLocation;
            }
            else
            {
                path = bounceLocation;
            }

            // takeoff is timed by the hops BEFORE the input only (3 bounce points = 2 hops),
            // so the exit hop doesn't count
            int hopsToInput = bounceLocation.Length - 1;

            BeatEvent[] ev = JsonUtility.FromJson<BeatmapData>(beatmapJson.text).events;
            var spawned = new List<NutPath>();

            foreach (BeatEvent e in ev)
            {
                if (e.type != "input") continue;

                float firstHopBeat = e.beat - hopsToInput * beatsPerHop;

                NutPath nut = Instantiate(nutPrefab);
                nut.Init(conductor, path, beatsPerHop, firstHopBeat);
                spawned.Add(nut);
            }

            Nuts = spawned.ToArray();
        }
    }
}
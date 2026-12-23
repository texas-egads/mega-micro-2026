using TeamTen;
using UnityEngine;

namespace TeamTen
{
    public class Metronome : MonoBehaviour
    {
        public Conductor conductor;
        [SerializeField] private TextAsset beatmapJson;
        private BeatmapData data;
        private double nextBeatTime;
        private int currentBeatIndex;
        private bool isRunning;

        [SerializeField] private Judge judge;

        public double lastBeat;

        [Header("Audio")]
        [SerializeField] private AudioClip beatSound; // played on all other beats
        [SerializeField] private AudioClip accentSound; // played on beat 1
        private AudioSource beatAS;
        private AudioSource accentAS;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        private void Start()
        {

        }

        public void Begin()
        {
            nextBeatTime = 0.0f;
            currentBeatIndex = 0;

            // set up audio source
            SetupAudioSource();

            // parse data from beatmapJson
            data = JsonUtility.FromJson<BeatmapData>(beatmapJson.text);

            if (data == null || data.events == null)
            {
                Debug.Log("No BeatmapData!");
                return;
            }

        }

        // Update is called once per frame
        void Update()
        {
            if (conductor == null) return;

            // avoid infinute playing
            if (conductor.secPerBeat <= 0) return;

            if (isRunning && conductor.songPosition >= nextBeatTime)
            {
                // TODO: play different sound if beat is beat 1
                PlaySound();
                currentBeatIndex++;
                nextBeatTime += conductor.secPerBeat;
            }
        }

        private void PlaySound()
        {
            // guard to avoid going past beatmap data
            if (data?.events == null || currentBeatIndex >= data.events.Length) return;
            int signatureNumerator = (data == null || data.timeSignature == null) ? 4 : data.timeSignature[0];

            /*
            if (currentBeatIndex % signatureNumerator  == 0)
            {
               if (accentAS != null)
                {
                    accentAS.Play();
                }
            }
            */
            string beatVal = data.events[currentBeatIndex].type;
            
            if (beatVal.Equals("cue"))
            {
                accentAS.Play();
            }

            else if (beatVal.Equals("input"))
            {
                beatAS.Play();
            }
        }

        public void StopSound()
        {
            isRunning = false;
        }

        private void SetupAudioSource()
        {
            // create beatAS
            beatAS = Managers.AudioManager.CreateAudioSource();
            Debug.Assert(beatAS != null, "Failed to create beatAS!");
            if (beatAS == null) return;

            // link beatSound to beatAS
            beatAS.clip = beatSound;
            beatAS.loop = false;

            // create accentAS
            accentAS = Managers.AudioManager.CreateAudioSource();
            Debug.Assert(accentAS != null, "Failed to create accentAS!");
            if (accentAS == null) return;

            // link accentSound to accentAS
            accentAS.clip = accentSound;
            accentAS.loop = false;

            isRunning = true;
        }

        public int[] loadScoreTable()
        {
            return new int[data.events.Length];
        }

        public string GetBeatType(int index)
        {
            return data.events[index].type;
        }
    }
}

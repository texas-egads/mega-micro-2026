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


        [Header("Audio")]
        [SerializeField] private AudioClip beatSound; // played on all other beats
        [SerializeField] private AudioClip accentSound; // played on beat 1
        private AudioSource beatAS;
        private AudioSource accentAS;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        private void Start()
        {
            Begin();
        }

        private void Begin()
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

            if (conductor.songPosition >= nextBeatTime)
            {
                // TODO: play different sound if beat is beat 1
                PlaySound(currentBeatIndex);
                currentBeatIndex++;
                nextBeatTime += conductor.secPerBeat;
            }
        }

        private void PlaySound(int currentBeatIndex)
        {
            int signatureNumerator = data.timeSignature[0];

            if (currentBeatIndex % signatureNumerator  == 0)
            {
               if (accentAS != null)
                {
                    accentAS.Play();
                }
            }

            else
            {
                if (beatAS != null)
                {
                    beatAS.Play();
                }
            }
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
        }
    }
}

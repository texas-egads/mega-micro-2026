using System;
using TeamTen;
using UnityEngine;
using UnityEngine.Audio;

namespace TeamTen
{
    public class Judge : MonoBehaviour
    {
        [SerializeField] private Conductor conductor;
        [SerializeField] private Metronome metronome;

        // Score metrics
        public float inputOffset = 0.373f; // latency compensation for judging
        private float scoreRange = 0.4f;
        private int[] scores;
        

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            Debug.Assert(metronome != null, "Metronome not found!");
            if (metronome == null) return;
        }

        public void Begin()
        {
            scores = metronome.loadScoreTable();
        }

        // Update is called once per frame
        void Update()
        {

        }

        public void StopScoring()
        {
        }

        public int GetBeatScore()
        {
            double timeOfInput = conductor.songPosition - inputOffset;
            int beatIndex = (int) Math.Round(timeOfInput / conductor.secPerBeat);
            // check if song finished or hasn't started
            if (beatIndex < 0 || beatIndex >= scores.Length)
            {
                return 0;
            }
            double signedError = timeOfInput - beatIndex * conductor.secPerBeat;
            Debug.Log($"beat {beatIndex}, error {signedError * 1000:F0} ms");
            // Check if beat previously pressed
            if (scores[beatIndex] != 0)
            {
                Debug.Log("Already pressed!");
                //scores[beatIndex] = -1;
                return -1;
            } 
            // Check if scoring is needed

            else if (!metronome.GetBeatType(beatIndex).Equals("input"))
            {
                return 0;
            }
            else
            {
                double absError = Math.Abs(timeOfInput - beatIndex * conductor.secPerBeat);
                // Updates the correct beat pressed depending on if the timing is within a certain range
                double finalScore = 1 - absError / (conductor.secPerBeat / 2);
                Debug.Log(finalScore);
                int result = (finalScore >= 1 - scoreRange) ? 1 : -1;
                scores[beatIndex] = result;
                return result;
            }
            
        }



        public int[] GetScores()
        {
            return scores;
        }
    }
}


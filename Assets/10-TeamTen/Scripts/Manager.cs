using System.Collections;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

namespace TeamTen
{
    public class Manager : MonoBehaviour
    {
        [SerializeField] private Conductor _conductor;
        [SerializeField] private Metronome _metronome;
        [SerializeField] private Judge _judge;

        [SerializeField] private DisplayText _displayText;

        public bool isRunning = false;
        public bool inputPressed = false;

        public int totalScore = 0;
        private int minScoreNeeded = 4;

        private float audioWaitTime = 1f;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            StartGame();
        }

        public void StartGame()
        {
            _metronome.Begin();
            _judge.Begin();
            StartCoroutine(PlayAudio());
            isRunning = true;
        }

        IEnumerator PlayAudio()
        {
            _conductor.Begin();
            yield return new WaitForSeconds(Mathf.Ceil((float) _conductor.clipLength / _conductor.playbackSpeed) + audioWaitTime);
            StopGame();
        }


        // Update is called once per frame
        void Update()
        {
            if (isRunning)
            {
                _displayText.showScore(totalScore, minScoreNeeded);
                CheckKeyPressed();
            }
            if (totalScore >= minScoreNeeded)
            {
                //Debug.Log("You win!");
                _displayText.showWin();
                StopGame();
            }

        }

        public void StopGame()
        {
            isRunning = false;
            _metronome.StopSound();
            _judge.StopScoring();
            if (totalScore < minScoreNeeded)
            {
                _displayText.showLose();
                Managers.MinigamesManager.DeclareCurrentMinigameLost();
            }
            else
            {
                Managers.MinigamesManager.DeclareCurrentMinigameWon();
            }
            Managers.MinigamesManager.EndCurrentMinigame();
        }

        public void CheckKeyPressed()
        {
            if (Input.GetButtonDown("Space"))
            {
                if (!inputPressed)
                {
                    //GetBeatScore();
                    int result = _judge.GetBeatScore();
                    //Debug.Log(result);
                    if (result == 1)
                    {
                        totalScore++;
                    }
                }
                else
                {
                    inputPressed = true;
                }
            }
            else
            {
                inputPressed = false;
            }
        }
    }

}

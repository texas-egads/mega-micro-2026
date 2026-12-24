using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;



namespace AceFace
{
    public class ComboManager : MonoBehaviour
    {
        public MotionManager motionManager;
        public TextMeshProUGUI diffText;
        public TextMeshProUGUI cstat;
        public TextMeshProUGUI tstat;
        public AnimationCurve comboLength;
        public AudioClip AHHH;
        public AudioClip Hit;
        public AudioClip Felled;
        public AudioClip Servin;
        private AudioSource sfx;
        private bool canInput = false;
        private bool debug = false;
        public int comboCount;
        private List<char> inputBuffer = new List<char>();
        private List<char> fullCombo = new List<char>();

        void Start()
        {
            canInput = true;
            float difficulty = Managers.MinigamesManager.GetCurrentMinigameDifficulty();
            AudioSource loop = Managers.AudioManager.CreateAudioSource();
            loop.loop = true;
            loop.clip = Servin;
            loop.volume = 0.2f;
            loop.Play();
            // diffText.text = $"Current Difficulty: {difficulty.ToString()}";
            comboCount = Mathf.CeilToInt(comboLength.Evaluate(difficulty));
            sfx = Managers.AudioManager.CreateAudioSource();
            CreateCombo();
            motionManager.Highlight(fullCombo[0]);
        }

        void Update()
        {
            char? pressedKey = GetDirectionalKeyPressed();
            if (pressedKey.HasValue && canInput)
            {
                var lastInput = inputBuffer.Count;
                inputBuffer.Add(pressedKey.Value);
                if (lastInput < fullCombo.Count && pressedKey.Value == fullCombo[lastInput])
                {
                    // advance
                    motionManager.HitDat();
                    sfx.pitch = UnityEngine.Random.Range(0.9f, 1.5f);
                    sfx.PlayOneShot(Hit);
                    if (inputBuffer.Count < fullCombo.Count){
                        motionManager.Highlight(fullCombo[inputBuffer.Count]);
                    } else {
                        motionManager.Highlight('\0');
                    }
                }
                else
                {
                    // loss  | || || |_
                    // Debug.Log($"Loss!!!! - exp: {pressedKey.Value}, seq: {fullCombo[inputBuffer.Count]}");
                    AudioSource felled = Managers.AudioManager.CreateAudioSource();
                    felled.PlayOneShot(Felled);

                    motionManager.HaltDat();
                    motionManager.Highlight('\0');
                    Managers.MinigamesManager.DeclareCurrentMinigameLost();
                    Managers.MinigamesManager.EndCurrentMinigame(1f);
                    this.enabled = false;
                }
            }
            CheckCombo();
            // if (Input.GetKeyDown(KeyCode.Period))
            // {
            //    debug = !debug; 
            // }
            // if (cstat != null && tstat != null && debug)
            // {
            //     cstat.text = $"Combo: [{string.Join(", ", inputBuffer)}] {inputBuffer.Count}";
            //     tstat.text = $"Target: [{string.Join(", ", fullCombo)}] {fullCombo.Count}";
            // }
            // else
            // {
            //     diffText.text = "";
            //     cstat.text = "";
            //     tstat.text = "";
            // }
        }

        char? GetDirectionalKeyPressed()
        {
            if (Input.GetKeyDown(KeyCode.W)) return 'U';
            if (Input.GetKeyDown(KeyCode.S)) return 'D'; 
            if (Input.GetKeyDown(KeyCode.A)) return 'L'; 
            if (Input.GetKeyDown(KeyCode.D)) return 'R'; 
            if (Input.GetKeyDown(KeyCode.Space)) return 'S';
            return null;
        }

        private void CreateCombo()
        {
            for (int i = 0; i < comboCount; i++)
            {
                int rand = UnityEngine.Random.Range(1,6);
                switch (rand)
                {
                    case 1: fullCombo.Add('U'); break;
                    case 2: fullCombo.Add('D'); break;
                    case 3: fullCombo.Add('L'); break;
                    case 4: fullCombo.Add('R'); break;
                    case 5: fullCombo.Add('S'); break;
                }
            }
        }
        private void CheckCombo()
        {
           if (Match(fullCombo) && canInput)
            {
                AudioSource heavenly = Managers.AudioManager.CreateAudioSource();
                heavenly.PlayOneShot(AHHH, 0.8f);

                motionManager.EatDat();
                Managers.MinigamesManager.DeclareCurrentMinigameWon();
                Managers.MinigamesManager.EndCurrentMinigame(2f);
                this.enabled = false;
            }
        }

        bool Match(List<char> sequence)
        {
            if (sequence.Count == 0) return false;
            if (inputBuffer.Count < fullCombo.Count) return false;
            int offset = inputBuffer.Count - fullCombo.Count;
            for (int i = 0; i < sequence.Count; i++) {
                if (inputBuffer[offset + i] != sequence[i]) return false;
            }
            return true;
        }
    }
}
using System;
using UnityEngine;

namespace pingypenguin
{
    public class PlayerController : MonoBehaviour
    {
        // Speed of slice horizontally
        private float horizontalSpeed = 15f;
        private float currentSpeed = 0f;
        private float accelRate = 0.05f;
        private float decelRate = 0.2f;
        // Relative boundary for horizontal motion
        private float maxHorizOffset = 2.5f;
        // Relative boundary for vertical motion - marks when steak is fully sliced
        private float maxVerticalOffset = 3.25f;

        // Slices used when difficulty is at min (0)
        private float minSlicesNeeded = 10f;
        // Slices used when difficulty is at max (1)
        private float maxSlicesNeeded = 20f;

        // Actual slices needed
        private float slicesNeeded;

        private Vector2 startPos;
        private bool gameEnded; 

        [SerializeField] private Steak steak;
        [SerializeField] private AudioClip sliceClip;
        [SerializeField] private AudioClip winClip;
        [SerializeField] private AudioClip musicClip;
        [SerializeField] private Sprite happyRat;
        private Rigidbody2D rb;
        private SpriteRenderer sr;

        private ParticleSystem ps;
        [SerializeField] private float startParticleRate;

        private AudioSource sliceSource;
        private AudioSource musicSource;
        private AudioSource winSource;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            gameEnded = false;

            startPos = new Vector2(transform.position.x, transform.position.y);
            // Retrieves difficulty to determine how many full slices are needed to win
            float difficulty = Managers.MinigamesManager.GetCurrentMinigameDifficulty();
            slicesNeeded = minSlicesNeeded + (maxSlicesNeeded - minSlicesNeeded) * difficulty;

            rb = GetComponent<Rigidbody2D>();
            sr = GetComponent<SpriteRenderer>();

            ps = GetComponent<ParticleSystem>();
            ps.Play();

            // Set up audio sources
            sliceSource = Managers.AudioManager.CreateAudioSource();
            sliceSource.clip = sliceClip;
            sliceSource.loop = true;
            sliceSource.Play();

            musicSource = Managers.AudioManager.CreateAudioSource();
            musicSource.clip = musicClip;
            musicSource.Play();

            winSource = Managers.AudioManager.CreateAudioSource();
            winSource.clip = winClip;
        }

        // Update is called once per frame
        void Update()
        {
            if (!gameEnded)
            {
                float moveAmtY = Move();
                ShowSlice(moveAmtY);

                // We win if the player has reached the end of the steak!
                if (transform.position.y == startPos.y - maxVerticalOffset)
                {
                    Win();
                }
            }
        }

        // Move the player based on input in the horizontal axis
        private float Move()
        {
            // Determine horizontal movement based on input - holding input will lead to more horizontal motion
            currentSpeed = NewSpeed();
            float moveAmtX = Math.Abs(Input.GetAxis("Horizontal")) * Input.GetAxis("Horizontal") * horizontalSpeed * Time.deltaTime;
            // float moveAmtX = currentSpeed;
            float expectedX = transform.position.x + moveAmtX;
            float actualX = Mathf.Clamp(expectedX, startPos.x, startPos.x + maxHorizOffset);
            currentSpeed = (actualX - transform.position.x) == 0 ? 0 : currentSpeed;

            // Vertical movement based on change in horizontal position - more horizontal motion -> more vertical motion
            float moveAmtY = maxVerticalOffset * Mathf.Abs(actualX - transform.position.x) / (slicesNeeded * maxHorizOffset);
            float actualY = Mathf.Max(startPos.y - maxVerticalOffset, transform.position.y - moveAmtY);

            // Update player's position based on calculated x and y positions
            transform.position = new Vector2(actualX, actualY);
            return moveAmtY;
        }

        // Custom acceleration/deceleration to retrieve the new speed
        private float NewSpeed()
        {
            float targetSpeed = Input.GetAxisRaw("Horizontal") * horizontalSpeed;
            float rateToUse = Math.Abs(targetSpeed) > Math.Abs(currentSpeed) ? accelRate : decelRate;
            rateToUse *= targetSpeed > currentSpeed ? 1 : -1;
            float expectedSpeed = currentSpeed + Time.deltaTime * rateToUse;
            if (rateToUse > 0)
            {
                expectedSpeed = Math.Min(expectedSpeed, targetSpeed);
            }
            else
            {
                expectedSpeed = Math.Max(expectedSpeed, targetSpeed);
            }
            return expectedSpeed;
        }

        // Show the slice by emitting particles and playing the slice sound effect
        private void ShowSlice(float moveAmtY)
        {
            var particleEmission = ps.emission;

            // Only play the slice sound and emit particles if the player/knife is actually moving (aka slicing)
            if (moveAmtY == 0)
            {
                sliceSource.Pause();
                particleEmission.rateOverTime = 0f;
            } 
            else if (!sliceSource.isPlaying)
            {
                sliceSource.UnPause();
                particleEmission.rateOverTime = startParticleRate;
            }
        }

        // Perform actions to indicate the minigame has been beaten
        private void Win()
        {
            gameEnded = true;

            // Trigger rat's win "animation"
            rb.gravityScale = 2f;
            sr.sprite = happyRat;

            // Stop steak slicing, make steak fall
            sliceSource.Pause();
            var particleEmission = ps.emission;
            particleEmission.rateOverTime = 0f;
            steak.FullySliced();

            // Play win sound
            musicSource.Stop();
            winSource.Play();
            
            // Actually end minigame
            Managers.MinigamesManager.DeclareCurrentMinigameWon();
            Managers.MinigamesManager.EndCurrentMinigame(1.5f);
        }
    }
}

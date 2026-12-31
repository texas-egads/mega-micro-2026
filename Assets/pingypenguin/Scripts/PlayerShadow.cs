using UnityEngine;

namespace pingypenguin
{
    public class PlayerShadow : MonoBehaviour
    {
        // Player transform to follow and track
        [SerializeField] private Transform player;
        private SpriteRenderer sr;

        // Store starting and ending shadow transparencies
        private float startAlpha;
        [SerializeField] private float destAlpha = (200f / 255f);
        
        // Store starting and ending shadow sizes
        private float startScaleMult;
        [SerializeField] private float destScaleMult = 0.5f;

        // Store starting distance from player
        private float startDist;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            sr = GetComponent<SpriteRenderer>();
            startAlpha = sr.color.a;
            startDist = player.position.y - transform.position.y;
            startScaleMult = transform.localScale.x;
        }

        // Update is called once per frame
        void Update()
        {
            transform.position = new Vector2(player.position.x - 1.25f, transform.position.y);
            ChangeShadow();
        }

        // Move and update shadow based on relative proximity to player - called every frame
        private void ChangeShadow()
        {
            float currDist = player.position.y - transform.position.y;
            float proximityPercent = (startDist - currDist) / startDist;

            if (proximityPercent > 0)
            {
                // Scale transparency based on proximity to player
                Color c = sr.color;
                c.a = startAlpha + (destAlpha - startAlpha) * proximityPercent;
                sr.color = c;

                // Scale shadow size based on player's proximity
                float newScaleMult = destScaleMult + (startScaleMult - destScaleMult) * (1 - proximityPercent);
                transform.localScale = new Vector3(newScaleMult, newScaleMult, 1);
            }
        }
    }
}

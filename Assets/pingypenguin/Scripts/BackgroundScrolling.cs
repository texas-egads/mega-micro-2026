using UnityEngine;

namespace pingypenguin
{
    public class BackgroundScrolling : MonoBehaviour
    {
        [SerializeField] private float horizScrollSpeed = 2f;
        [SerializeField] private float vertScrollSpeed = 1f;

        private float spriteWidth;
        private float spriteHeight;
        private float originX;
        private float originY;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            originX = transform.position.x;
            originY = transform.position.y;

            SpriteRenderer sr = GetComponent<SpriteRenderer>();
            Bounds spriteBounds = sr.sprite.bounds;
            spriteWidth = spriteBounds.size.x;
            spriteHeight = spriteBounds.size.y;
        }

        // Update is called once per frame
        void Update()
        {
            transform.Translate(-horizScrollSpeed * Time.deltaTime, vertScrollSpeed * Time.deltaTime, 0);

            // Wrap background horizontally if it goes too far left
            if (transform.position.x < (originX - spriteWidth))
            {
                transform.Translate(spriteWidth, 0, 0);
            }
            // Wrap background vertically if it goes too far up
            if (transform.position.y > (originY + spriteHeight))
            {
                transform.Translate(0, -spriteHeight, 0);
            }
        }
    }
}

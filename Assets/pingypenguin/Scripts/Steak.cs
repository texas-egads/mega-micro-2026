using UnityEngine;

namespace pingypenguin
{
    public class Steak : MonoBehaviour
    {

        private Rigidbody2D rb;
        [SerializeField] private ParticleSystem starPs;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        // Update is called once per frame
        void Update()
        {
            
        }

        public void FullySliced()
        {
            rb.gravityScale = 4f;
            starPs.Play();
        }
    }
}

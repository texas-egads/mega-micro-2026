using SpiderFrogStudios;
using UnityEngine;

namespace SpiderFrogStudios
{
    public class GrabCheese : MonoBehaviour
    {
        [SerializeField] private GameObject cheese;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                if (cheese != null)
                {
                    Destroy(cheese);
                    GetComponent<Animator>().SetBool("gameWon", true);
                    Managers.MinigamesManager.DeclareCurrentMinigameWon();
                    Managers.MinigamesManager.EndCurrentMinigame(3f);
                    GameSetup.isMinigameWon = true;
                }
            }
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.gameObject.CompareTag("Object 1"))
            {
                cheese = collision.gameObject;
            }
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            if (collision.gameObject.CompareTag("Object 1"))
            {
                cheese = null;
            }
        }
    }
}
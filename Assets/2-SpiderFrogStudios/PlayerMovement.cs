using UnityEngine;

namespace SpiderFrogStudios
{
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private float moveSpeed;
        private Vector2 movementInput;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {
            movementInput.x = Input.GetAxis("Horizontal");
            movementInput.y = Input.GetAxis("Vertical");
            movementInput.Normalize();
            transform.position += (Vector3)movementInput * moveSpeed * Time.deltaTime;
        }
    }
}

using UnityEngine;
namespace GoldenLightning2
{ 
public class IngredientManager : MonoBehaviour
{
    [SerializeField] public GameObject shelfRandomizer;
    //[SerializeField] public Vector2[] locations = new Vector2[3];
    [SerializeField] public Rigidbody2D mouse;
    [SerializeField] private SpriteRenderer sr;
    [SerializeField] private Collider2D c2d;
    [SerializeField] private Rigidbody2D r2d2;

    public bool touching;
    public bool collected;

    void OnEnable()
    {
        sr = GetComponent<SpriteRenderer>();
        c2d = GetComponent<Collider2D>();
        r2d2 = GetComponent<Rigidbody2D>();
        //transform.position = locations[shelfRandomizer.GetComponent<ShelfRandomizer>().randomNum];
    }

        void OnTriggerEnter2D(Collider2D other)
        {
            //Debug.Log(gameObject.name + " touched" + other.name);
            if (other.attachedRigidbody == mouse)
            {
                touching = true;
            }
        }

        void OnTriggerExit2D(Collider2D other)
        {
            if(other.attachedRigidbody == mouse)
            {
                touching = false;
            }
        }

        public bool TryCollect()
        {
            if (touching && !collected)
            {
                collected = true;
                touching = false;

                sr.enabled = false;
                c2d.enabled = false;

                return true;
            }

            return false;
        }

    }
}

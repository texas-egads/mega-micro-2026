using UnityEngine;

public class Randomize : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Rigidbody2D rb;
    private int randomInt;
    private double scaledown;
    public enum FlipState
    {
        Flip1,
        Flip2,
        GameOver
    }
    [SerializeField] private FlipState curr = FlipState.Flip1;
    void Start()
    {
                rb = GetComponent<Rigidbody2D>();

        rb.position = new Vector2(0, -4);
        scaledown = 6;
        transform.localScale = new Vector2((int)scaledown,1);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Move()
    {


        if(curr == FlipState.Flip2)
        {
            scaledown *= 0.99;
            if(scaledown >= 1)
            {
                transform.localScale = new Vector2((int)scaledown,1);
            }
            curr = FlipState.Flip1;

        }
        else
        {
            curr = FlipState.Flip2;
        }

        randomInt = Random.Range(-8+(int)scaledown, 8-(int)scaledown);
        rb.position = new Vector2(randomInt, -4);
        


        
    }
}

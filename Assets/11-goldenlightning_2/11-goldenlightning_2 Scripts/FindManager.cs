using System.Globalization;
using System.Collections;
using UnityEngine;
namespace GoldenLightning2
{
public class FindManager : MonoBehaviour
{
    public bool completedRound = false;
    [SerializeField] private FrostingManager frostingManager;
    [SerializeField] private GameObject Shelf;
    [SerializeField] private GameObject Audio;
    public int number;

    public float speed;
    private bool perfect;
    private SpriteRenderer sDisplay;
    private Collider2D c2d;
    private Rigidbody2D rb;
    private bool waiting;
    [SerializeField] public IngredientManager sugar;
    [SerializeField] public IngredientManager dye;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {
        waiting = false;
        rb = GetComponent<Rigidbody2D>();
        perfect = true;
        number = Shelf.GetComponent<ShelfRandomizer>().randomNum;
        sDisplay = Shelf.GetComponent<ShelfRandomizer>().shelfDisplay;
        c2d = GetComponent<Collider2D>();

    }

    void Update()
    {
        if (frostingManager.isGameOver || completedRound || waiting)
            {
                return;
            }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.linearVelocity = Vector2.zero;
            if (dye.TryCollect() || sugar.TryCollect())
                {
                    Audio.GetComponent<FrostingAudio>().PlayC();
                }
            else
                {
                    Audio.GetComponent<FrostingAudio>().PlayI();
                    perfect = false;
                    frostingManager.loseHeart();
                    if (frostingManager.isGameOver)
                    {
                        waiting = false;
                    }
                }
            if (sugar.collected && dye.collected && !frostingManager.isGameOver)
                {
                    if (perfect)
                    {
                        frostingManager.addStar();
                    }
                    waiting = true;
                    StartCoroutine(DelayedAction());
                    //waiting = false;
                    //completedRound = true;

                }
            
        }
        else if (Input.GetKey(KeyCode.W)) 
        {
            rb.linearVelocity = Vector2.up * speed;
        }
        else  if (Input.GetKey(KeyCode.A)) 
        {
            rb.linearVelocity = Vector2.left * speed;
        }
        else  if (Input.GetKey(KeyCode.S)) 
        {
            rb.linearVelocity = Vector2.down * speed;
        }
        else  if (Input.GetKey(KeyCode.D)) 
        {
            rb.linearVelocity = Vector2.right * speed;
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
        
    }
    IEnumerator DelayedAction()
        {
            yield return new WaitForSeconds(1f);
            completedRound = true;
        }

}

}

using UnityEngine;
//using UnityEngine.Color;
using System.Collections;

public class ColorChange : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public SpriteRenderer spriteRenderer;
    private bool isFlipping = false;
    private int flipnum;
    void Start()
    {
        
        spriteRenderer = GetComponent<SpriteRenderer>();  
    }

    // Update is called once per frame
    void Update()
    {
    }
    public void Raw()
    {
                spriteRenderer.sprite= Resources.Load<Sprite>("Raw");
                transform.localScale = new Vector2(.5f,.5f);

    }
    public void Burnt()
    {
               spriteRenderer.sprite= Resources.Load<Sprite>("Burning");
               transform.localScale = new Vector2(.3f,.3f);


    }
    public void Perfect()
    {
                spriteRenderer.sprite= Resources.Load<Sprite>("pancake");
                transform.localScale = new Vector2(.2f,.2f);


    }
     public void Flip1(int flip)
    {
        flipnum = flip;
        if (!isFlipping)
        {
            StartCoroutine(FlipCoroutine());
        }
    }

    private IEnumerator FlipCoroutine()
    {

        isFlipping = true;
        float elapsed = 0f;
        float duration = .2f;

        float start = transform.eulerAngles.x;
        float end = start + 180f;

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        float jumpHeight = 2.0f;

        // Wait one frame so Reset()'s rb.position = new Vector2(-8, -4) finishes first
        yield return null; 
        Vector2 startPos = rb.position;
        Vector2 offScreen;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float percent = elapsed / duration;

            // Rotate smoothly
            float curr = Mathf.Lerp(start, end, percent);
            transform.eulerAngles = new Vector3(curr, transform.eulerAngles.y, transform.eulerAngles.z);

            // Hop smoothly from (-8, -4)
            float jump = Mathf.Sin(percent * Mathf.PI) * jumpHeight;
            offScreen = new Vector2(startPos.x + 10f,startPos.y +  jump); 

            if(flipnum == 2)
            {
                rb.MovePosition(Vector2.Lerp(startPos,offScreen,percent));
            }
            else{
                rb.MovePosition(startPos + new Vector2(0f, jump));
            }
            
            yield return null;
        }

        if(flipnum == 2){
        // --- PHASE 2: Teleport to the OTHER SIDE off-screen & Flip BACK ONTO STOVE ---
        Vector2 reEntryStartPos = new Vector2(-5f, 2.33f); // High above the new X position (-5f)
        Vector2 stovePos = new Vector2(0f, 2.33f);         // Target landing spot on the stove
        rb.position = reEntryStartPos;

        elapsed = 0f;
        float enterDuration = 0.2f;
        start = transform.eulerAngles.x;
        end = start + 180f; // Extra half-flip so it lands upside down (cooked side)

        while (elapsed < enterDuration)
        {
            elapsed += Time.deltaTime;
            float percent = elapsed / enterDuration;

            // Ease-out downward onto the stove (starts fast, lands smoothly)
            float easeOut = 1f - (1f - percent) * (1f - percent);
            rb.MovePosition(Vector2.Lerp(reEntryStartPos, stovePos, easeOut));

            float curr = Mathf.Lerp(start, end, percent);
            transform.eulerAngles = new Vector3(curr, transform.eulerAngles.y, transform.eulerAngles.z);

            yield return null;
        }
        }
        // Snap cleanly to final state
        transform.eulerAngles = new Vector3(end, transform.eulerAngles.y, transform.eulerAngles.z);

       
        

        yield return null;
        Raw();
        isFlipping = false;
    }
}
using UnityEngine;
using System.Collections;
using TMPro;
public class LineTime : MonoBehaviour
{
    private double velocity;
    private int pts;
    [SerializeField] private Collider2D otherCollider;
    private Rigidbody2D rb;
    private GameObject goal;
    private GameObject pancake;
    private float time;
    private int flip;

    [SerializeField] private TMP_Text scoreText;
    AudioSource music;
    [SerializeField] private AudioClip Pancake2;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreText = FindFirstObjectByType<TMP_Text>();  
        music = Managers.AudioManager.CreateAudioSource();
        if(Pancake2 != null && music != null)
        {
            music.clip = Pancake2;
            music.loop = true;
            music.volume = 0.5f;
            music.Play();
        }
     
        flip = 0;
        time = 0;
        pts = 0;
        goal = GameObject.FindWithTag("Object 2");
        pancake = GameObject.FindWithTag("Object 1");
        pancake.GetComponent<ColorChange>().Raw();


        if (goal != null)
        {
        otherCollider = goal.GetComponent<Collider2D>();
        }  
        
        velocity=3;
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        
        time+=Time.deltaTime;
        if (time >= 10.0f)
        {
            End();
        }
        rb.linearVelocity = new Vector2((int)velocity, 0);

        //if space clicked, checkCollide
        //if not, reset
        if(Input.GetKeyDown(KeyCode.Space)){
            CheckCollide();
        }
        if(rb.position.x >= 8)
        {
            Reset();
        }
        if (rb.IsTouching(otherCollider))
        {
            pancake.GetComponent<ColorChange>().Perfect();
        }
        else if (rb.position.x >= 0)
        {
            pancake.GetComponent<ColorChange>().Burnt();

        }
        else {
            pancake.GetComponent<ColorChange>().Raw();

        }
        
    }

    private void CheckCollide()
    {

        if (rb.IsTouching(otherCollider))
        {
            pts++;
            if(velocity < 20){
            velocity*= 1.5;
            }
            
            
        }
        if(flip == 1)
        {
            flip = 2;
        }
        else
        {
            flip = 1;
        }

            pancake.GetComponent<ColorChange>().Flip1(flip);

            Invoke("Reset",.2f);
        
    }

    private void Reset()
    {
        
        rb.position = new Vector2(-8, -4);
        
        goal.GetComponent<Randomize>().Move();

    }
    void End()
    {
        
        pancake.GetComponent<SpriteRenderer>().sprite = Resources.Load<Sprite>("Flipping");
        scoreText.text = "Score: "+ pts;
        if (pts > 8)
        {
             Managers.MinigamesManager.DeclareCurrentMinigameWon();
        }
        else
        {
            Managers.MinigamesManager.DeclareCurrentMinigameLost();
        }
        
    }
}

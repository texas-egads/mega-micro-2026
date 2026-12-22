using System;
using UnityEngine;
using UnityEngine.Events;
namespace GoldenLightning
{
    public class TemperatureCheck : MonoBehaviour
{
    public float speed = 10f;
    public Transform yellowBar;
    public Transform greenBar;
    private Rigidbody2D rb;
    public bool firstTry = true;
    public bool winStar = false;
    public bool completedRound = false;

    [SerializeField] private UnityEvent randomBars = new UnityEvent();

    private Vector2 starting;
    [SerializeField] private DumplingManager dumplingManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        starting = rb.position;
    }
    void OnEnable()
    {
        //rb.linearVelocity = Vector2.right * speed;
        Beginning();
    }

    public void Beginning()
    {
        firstTry = true;
        winStar = false;
        completedRound = false;
        rb.linearVelocity = Vector2.right * speed;
        ResetTicker();
    }
    void Update()
    {
        if (completedRound || dumplingManager.isGameOver)
            {
        
                return;
            }
       
        Vector3 current = transform.position;
        if (Input.GetKeyDown(KeyCode.Space))
            {
                rb.linearVelocity = Vector2.zero;
                checkTemp(current);
                firstTry = false;
                
            }
        else if (current.x <= -7)
            {
                
                rb.linearVelocity = Vector2.right * speed;
            }
        else if (current.x >= 7)
            {
                
                rb.linearVelocity = Vector2.left * speed;
            }

    }
    void checkTemp(Vector3 current)
        {
            if (current.x >= yellowBar.position.x - 1.75 && current.x <= yellowBar.position.x + 1.75)
            {
                if (current.x >= greenBar.position.x - .5 && current.x <= greenBar.position.x + .5 && firstTry)
                {
                    winStar = true;
                    dumplingManager.addStar();
                }
                completedRound = true;
                
            }
            else
            {
                dumplingManager.loseHeart();
                if(!dumplingManager.isGameOver)
                {
                    ResetTicker();
                }
                else
                {
                    completedRound = true;
                }
            }
            
        }

        public void ResetTicker()
        {
            rb.linearVelocity = Vector2.zero;
            randomBars.Invoke();
            rb.position = starting;
            rb.linearVelocity = Vector2.right * speed;
        }
    }

    
}


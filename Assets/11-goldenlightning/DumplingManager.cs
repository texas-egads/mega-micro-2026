using System.Drawing;
using UnityEngine;
namespace GoldenLightning
{
    public class DumplingManager : MonoBehaviour
{
    
    [SerializeField] private GameObject audios;
    [SerializeField] private GameObject BoilerScene1;
    [SerializeField] private GameObject SteamScene;
    //[SerializeField] private GameObject EndScene;

    [SerializeField] private GameObject MinigamesManager;
    
     [SerializeField] private SpriteRenderer heartsDisplay;

    [SerializeField] private Sprite[] heartSprites = new Sprite[4];
    //[SerializeField] private Sprite[] starSprites = new Sprite[4];

    public int stage;
    private int prevStage = -1;

    [SerializeField] private GameObject EndScene;

    public bool isGameOver = false;
    //private float startTime;

    public int starCount;
    public int heartCount;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        heartsDisplay = GetComponent<SpriteRenderer>();
        starCount = 0;
        heartCount = 3;
        isGameOver = false;
        //startTime = Time.time;
        stage = 0;
        heartsDisplay.sprite = heartSprites[heartCount];
        //starsDisplay.sprite = starSprites[starCount];
        
        
        EndScene.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (isGameOver)
            {
                return;
            }
        if (stage != prevStage)
            {
                prevStage = stage;
                BoilerScene1.SetActive(stage == 0);
                //BoilerScene2.SetActive(stage == 2);
                SteamScene.SetActive(stage == 1); 
                EndScene.SetActive(false);
            }
        
        if (stage == 0)
            {
                
                
                //BoilerScene1.GetComponentInChildren<TemperatureCheck>().Beginning();
                if (BoilerScene1.GetComponentInChildren<TemperatureCheck>().completedRound)
                {
                    stage++;
                   
                }
                
            }
        else if (stage == 1)
            {
                if(SteamScene.GetComponentInChildren<SteamerManagerScript>().completedRound)
                {
                    stage++;
                   
                }
            }
        else
            {   
                if (starCount >= 1 && heartCount >= 1)
                {
                    winner();
                }
                else
                {
                    loser();
                }
                isGameOver = true;
            }
    }

    public void UpdateUI()
        {
            if (heartsDisplay != null)
            {
                heartsDisplay.sprite = heartSprites[heartCount];
            }
        }

    public void loseHeart()
        {
            if (isGameOver)
            {
                return;
            }
            heartCount--;
            audios.GetComponent<DumplingAudio>().PlayI();
            UpdateUI();
           
            if (heartCount <= 0)
            {
                loser();
            }
        }
    public void addStar()
        {
            if (isGameOver)
            {
                return;
            }
            starCount++;
            //audios.GetComponent<DumplingAudio>().PlayI();
            UpdateUI();
           
            if (starCount >= 3)
            {
                winner();
            }
        }

    public void winner()
        {
            audios.GetComponent<DumplingAudio>().StopMusic();
           
            //isGameOver = true;
            stage = 3;
            showEnd();
            audios.GetComponent<DumplingAudio>().PlayW();
            EndScene.GetComponentInChildren<ScreenDisplayer>().UIWinner();
            Managers.MinigamesManager.DeclareCurrentMinigameWon();
            Managers.MinigamesManager.EndCurrentMinigame(2f);
            
        }
    public void loser()
        {
            audios.GetComponent<DumplingAudio>().StopMusic();
          
            //isGameOver = true;
            stage = 3;
            showEnd();
            audios.GetComponent<DumplingAudio>().PlayL();
            EndScene.GetComponentInChildren<ScreenDisplayer>().UILoser();
            Managers.MinigamesManager.DeclareCurrentMinigameLost();
            Managers.MinigamesManager.EndCurrentMinigame(2f);
            
        }
    private void showEnd()
        {
            audios.GetComponent<DumplingAudio>().StopMusic();
          
            isGameOver = true;
            BoilerScene1.SetActive(false);
            //BoilerScene2.SetActive(false);
            SteamScene.SetActive(false);
            EndScene.SetActive(true);
        }
    

    
}
}



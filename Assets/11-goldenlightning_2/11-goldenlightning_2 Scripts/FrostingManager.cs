using UnityEngine;
namespace GoldenLightning2 
{
public class FrostingManager : MonoBehaviour
{
   
    [SerializeField] private GameObject audios;
    [SerializeField] private GameObject FindScene;
    [SerializeField] private GameObject ColorScene;
 

    [SerializeField] private GameObject MinigamesManager;
    
     [SerializeField] private SpriteRenderer heartsDisplay;

    [SerializeField] private Sprite[] heartSprites = new Sprite[4];
    

    public int stage;
    private int prevStage = -1;

    [SerializeField] private GameObject EndScene;

    public bool isGameOver = false;


    public int starCount;
    public int heartCount;

    void Start()
    {
        heartsDisplay = GetComponent<SpriteRenderer>();
        starCount = 0;
        heartCount = 3;
        isGameOver = false;
    
        stage = 0;
        heartsDisplay.sprite = heartSprites[heartCount];
     
        
        
        EndScene.SetActive(false);
    }

    void Update()
    {
        if (isGameOver)
            {
                return;
            }
        if (stage != prevStage)
            {
                prevStage = stage;
                FindScene.SetActive(stage == 0);
                ColorScene.SetActive(stage == 1); 
                EndScene.SetActive(false);
            }
        
        if (stage == 0)
            {
                
                if (FindScene.GetComponentInChildren<FindManager>().completedRound)
                {
                    stage++;
                   
                }
                
            }
        else if (stage == 1)
            {
                if(ColorScene.GetComponentInChildren<ColorManager>().completedRound)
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
            audios.GetComponent<FrostingAudio>().PlayI();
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
            //Debug.Log(starCount);
            UpdateUI();
           
            if (starCount >= 3)
            {
                winner();
            }
        }

    public void winner()
        {
            audios.GetComponent<FrostingAudio>().StopMusic();
           
            stage = 3;
            showEnd();
            audios.GetComponent<FrostingAudio>().PlayW();
            EndScene.GetComponentInChildren<ScreenDisplayer>().UIWinner();
            Managers.MinigamesManager.DeclareCurrentMinigameWon();
            Managers.MinigamesManager.EndCurrentMinigame(3.5f);
            
        }
    public void loser()
        {
            audios.GetComponent<FrostingAudio>().StopMusic();
          
            stage = 3;
            showEnd();
            audios.GetComponent<FrostingAudio>().PlayL();
            EndScene.GetComponentInChildren<ScreenDisplayer>().UILoser();
            Managers.MinigamesManager.DeclareCurrentMinigameLost();
            Managers.MinigamesManager.EndCurrentMinigame(3.5f);
            
        }
    private void showEnd()
        {
            audios.GetComponent<FrostingAudio>().StopMusic();
          
            isGameOver = true;
            FindScene.SetActive(false);
            //BoilerScene2.SetActive(false);
            ColorScene.SetActive(false);
            EndScene.SetActive(true);
        }
}
}

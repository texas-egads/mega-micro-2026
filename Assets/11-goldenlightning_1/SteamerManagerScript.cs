using System;
using UnityEngine;
namespace GoldenLightning
{
    // get keyboard input and match to letter
    // randomely generate sets of letters
    // if incorrect keep letter, reduce heart
    // going to need visual inputs
    // manager inputs
    // manage sounds and animation later on
    public class SteamerManagerScript : MonoBehaviour
{
    [SerializeField] private GameObject Audio;
    [SerializeField] private DumplingManager dumplingManager;

    [SerializeField] private SpriteRenderer dumplingDisplay;
    [SerializeField] private Sprite[] dumplingSprites = new Sprite[8];

    [SerializeField] private GameObject[] letters = new GameObject[3];
    [SerializeField] private GameObject boils;
    //[SerializeField] private GameObject[] letterSets = new GameObject[7];

    //public int dumplingCount;
    //public int potCount;
    private bool perfect;
    private int currentLetter;
    private int currentRound;
    public bool completedRound;
    //public bool handlingPot;
    void OnEnable()
    {
        dumplingDisplay = GetComponent<SpriteRenderer>();
        perfect = true;
        completedRound = false;
        //handlingPot = true;
        currentLetter = 0;
        currentRound = 0;
        for (int i = 0; i < 3; i++)
            {
                letters[i].GetComponentInChildren<LetterHandling>().Generate();
            }
        dumplingDisplay.sprite = dumplingSprites[currentRound];
    }
    void Update()
    {
        if (completedRound || dumplingManager.isGameOver)
            {
                return;
            }
        if (currentRound > 0)
            {
                boils.SetActive(false);
            }
        int user = GetLetterInput();
        if (user != -1)
            {
                if (user == letters[currentLetter].GetComponentInChildren<LetterHandling>().randomNum)
                {
                    letters[currentLetter].GetComponentInChildren<LetterHandling>().ChangeColour(true);
                }
                else
                {
                    letters[currentLetter].GetComponentInChildren<LetterHandling>().ChangeColour(false);
                    perfect = false;
                    dumplingManager.loseHeart();
                    if (dumplingManager.isGameOver)
                        {
                            return;
                        }

                }
                currentLetter++;    
                if (currentLetter >= 3)
                {
                    currentLetter = 0;
                    currentRound++;
                    Audio.GetComponent<DumplingAudio>().PlayC();
                    dumplingDisplay.sprite = dumplingSprites[currentRound];
                    if (currentRound < 7)
                    {
                        for (int i = 0; i < 3; i++)
                        {
                            letters[i].GetComponentInChildren<LetterHandling>().Generate();
                        }
                    }
                    else
                    {
                        completedRound = true;
                        dumplingManager.addStar();
                        if (perfect)
                        {
                            dumplingManager.addStar();
                        }
                        return;
                    }
                }
                    
                
            }
        else
            {
               return; 
            }
        
    }
    private int GetLetterInput()
        {
            if(Input.GetKeyDown(KeyCode.W))
                return 0;
            else if(Input.GetKeyDown(KeyCode.A))
                return 1;
            else if(Input.GetKeyDown(KeyCode.S))
                return 2;
            else if(Input.GetKeyDown(KeyCode.D))
                return 3;
            else 
                return -1;
        }
}

}

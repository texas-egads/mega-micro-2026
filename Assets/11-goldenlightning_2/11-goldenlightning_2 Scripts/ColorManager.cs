using System.Collections;
using UnityEngine;
namespace GoldenLightning2 
{
    //Checks which input was when
    // checks if input matches color handling
    // awards stars for perfection and lost hearts for mistakes
    // runs 2 times
    // restarts at a mistake but keeps same generated color
public class ColorManager : MonoBehaviour
{
    [SerializeField] private GameObject Audio;
    [SerializeField] private FrostingManager frostingManager;
    [SerializeField] private GameObject colorInput1;
    [SerializeField] private GameObject colorInput2;
    [SerializeField] private ColorHandling currentColor;
    private bool perfect;
    private bool waiting;
    private int currentRound;
    private int prevInput = -1;
    public bool completedRound;
    void OnEnable()
    {
        
        perfect = true;
        waiting = false;
        completedRound = false;
        currentRound = 0;
        ClearInput();
        currentColor.GetComponentInChildren<ColorHandling>().Generate();
        
    }
    void Update()
    {
        if (completedRound || frostingManager.isGameOver || waiting)
            {
                return;
            }
        int user = GetLetterInput();
        if (user == -1)
            {
                return;
            }
        if (prevInput == -1)
            {
                if (currentColor.checker(user))
                    {
                        prevInput = user;
                        colorInput1.GetComponent<SpriteRenderer>().color = GetInput(user);
                    }
                else
                    {
                        Incorrect();
                    }
            }
        
        else
        {
            if (user * prevInput == currentColor.neededColor())
            {
                colorInput2.GetComponent<SpriteRenderer>().color = GetInput(user);
                Audio.GetComponent<FrostingAudio>().PlayC();
                currentRound++;
                waiting = true;
                StartCoroutine(DelayedAction());
            }
            else
                {
                    Incorrect();
                }
        }
        
    }
    private void Incorrect()
        {
            perfect = false;
            //Audio.GetComponent<Fro
            ClearInput();
            frostingManager.loseHeart();
        }
    
    private void ClearInput()
        {
            prevInput = -1;
            colorInput2.GetComponent<SpriteRenderer>().color = Color.gray;
            colorInput1.GetComponent<SpriteRenderer>().color = Color.gray;

        }
    
    IEnumerator DelayedAction()
        {
            yield return new WaitForSeconds(0.2f);
            if (frostingManager.isGameOver)
            {
                yield break;
            }

            if (currentRound < 2)
            {
                ClearInput();
                currentColor.Generate();
                waiting = false;
            }
            else
            {
                completedRound = true;
                frostingManager.addStar();
                if (perfect)
                {
                    frostingManager.addStar();
                }
            }
        }

    private Color GetInput(int user)
        {
            if (user == 2)
            {
                return Color.white;
            }
            else if (user == 3)
            {
                return Color.tomato;
            }
            else if (user == 5)
            {
                return Color.gold;
            }
            else if (user == 7)
            {
                return Color.deepSkyBlue;
            }
            else
            {
                return Color.gray;
            }
        }
    private int GetLetterInput()
        {
            if(Input.GetKeyDown(KeyCode.W))
            {
                /*
                if (prevInput == -1)
                {
                    colorInput1.GetComponent<SpriteRenderer>().color = Color.white;
                }
                else
                {
                    colorInput2.GetComponent<SpriteRenderer>().color = Color.white;
                }
                */
                return 2;
            }
            else if(Input.GetKeyDown(KeyCode.A))
                return 3;
            else if(Input.GetKeyDown(KeyCode.S))
                return 5;
            else if(Input.GetKeyDown(KeyCode.D))
                return 7;
            else 
                return -1;
        }
}
}

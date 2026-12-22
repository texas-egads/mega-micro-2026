using UnityEngine;

namespace GoldenLightning
{
    // make random numbers PER LETTER
    // communicate to manager which one
    public class LetterHandling : MonoBehaviour
{
    public int randomNum;
    [SerializeField] private SpriteRenderer letterDisplay;
    [SerializeField] private Sprite[] letterSprites = new Sprite[4];
    public void Generate()
    {
        letterDisplay = GetComponent<SpriteRenderer>();
        randomNum = Random.Range(0, 4);
        // 0 = W     1 = A     2 = S     3 = D
        letterDisplay.sprite = letterSprites[randomNum];
        letterDisplay.color = Color.white;

    }

    public void ChangeColour(bool val)
        {
            if (val)
            {
                letterDisplay.color = Color.grey;
            }
            else
            {
                letterDisplay.color = Color.softRed;
            }
        }


}

}


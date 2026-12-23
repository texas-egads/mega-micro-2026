//using System;
using UnityEngine;
namespace GoldenLightning2
{
    // Generates current color
    // assigns colors to prime numbers
    // manages display
    // returns current color
    // checks if any input mods the color
public class ColorHandling : MonoBehaviour
{
    [SerializeField] SpriteRenderer colorDisplay;
    /*
        W = White = 2
        A = Red = 3
        s = Yellow = 5
        D = Blue = 7
    */
    //public int[] mapping = {2, 3, 5, 7};
    public int input1;
    public int input2;
    //public int[] colorMapping = {4, 6, 10, 14, 9, 15, 21, 25, 35, 49};
    public void Generate()
    {

        int num = Random.Range(0, 10);
        if (num == 0)
            {
                colorDisplay.color = Color.white;
                input1 = 2;
                input2 = 2;
            }
        else if (num == 1)
            {
                colorDisplay.color = Color.lightPink;
                input1 = 2;
                input2 = 3;
            }
        else if (num == 2)
            {
                colorDisplay.color = Color.softYellow;
                input1 = 2;
                input2 = 5;
            }
        else if (num == 3)
            {
                colorDisplay.color = Color.lightSkyBlue;
                input1 = 2;
                input2 = 7;
            }
        else if (num == 4)
            {
                colorDisplay.color = Color.tomato;
                input1 = 3;
                input2 = 3;
            }
        else if (num == 5)
            {
                colorDisplay.color = Color.darkOrange;
                input1 = 3;
                input2 = 5;
            }
        else if (num == 6)
            {
                colorDisplay.color = Color.mediumOrchid;
                input1 = 3;
                input2 = 7;
            }
        else if (num == 7)
            {
                colorDisplay.color = Color.gold;
                input1 = 5;
                input2 = 5;
            }
        else if (num == 8)
            {
                colorDisplay.color = Color.limeGreen;
                input1 = 5;
                input2 = 7;
            }
        else if (num == 9)
            {
                colorDisplay.color = Color.deepSkyBlue;
                input1 = 7;
                input2 = 7;
            }

    }

    public bool checker(int user)
        {
            return user == input1 || user == input2;
        }
    
    public int neededColor()
        {
            return input1 * input2;
        }
}
}

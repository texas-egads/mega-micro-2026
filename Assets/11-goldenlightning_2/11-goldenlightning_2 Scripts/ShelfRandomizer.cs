using UnityEngine;
namespace GoldenLightning2 
{
public class ShelfRandomizer : MonoBehaviour
{
    [SerializeField] public SpriteRenderer shelfDisplay;
    [SerializeField] public Sprite[] shelfSprites = new Sprite[3];
    [SerializeField] private Transform sugar;
    [SerializeField] private Transform dye;

    [SerializeField] private Vector2[] sugarPositions = new Vector2[3];
    [SerializeField] private Vector2[] dyePositions = new Vector2[3];

    public int randomNum;

    void Start()
    {
        randomNum = Random.Range(0, 3);

        shelfDisplay.sprite = shelfSprites[randomNum];

        sugar.localPosition = sugarPositions[randomNum];
        dye.localPosition = dyePositions[randomNum];
    }

}

}

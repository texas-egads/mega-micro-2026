using UnityEngine;
namespace GoldenLightning2
{
public class StarConnector : MonoBehaviour
{
    [SerializeField] private FrostingManager frostingManager;
    [SerializeField] private SpriteRenderer sr;
    [SerializeField] private Sprite[] starSprites = new Sprite[4];
    
    void Update()
    {
        sr.sprite = starSprites[frostingManager.starCount];
        
    }
}
}

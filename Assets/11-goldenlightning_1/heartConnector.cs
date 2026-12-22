using UnityEngine;
namespace GoldenLightning
{
    
    public class heartConnector : MonoBehaviour
{
    [SerializeField] private DumplingManager dumplingManager;
    [SerializeField] private SpriteRenderer sr;
    [SerializeField] private Sprite[] starSprites = new Sprite[4];
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        sr.sprite = starSprites[dumplingManager.starCount];
        
    }
}
}


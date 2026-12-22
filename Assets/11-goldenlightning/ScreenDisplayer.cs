using UnityEngine;
namespace GoldenLightning
{
    public class ScreenDisplayer : MonoBehaviour
{
    [SerializeField] private SpriteRenderer sr;
    [SerializeField] private Sprite[] displays = new Sprite[2];
//[SerializeField] private DumplingManager dumplingManager;
    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }
    public void UIWinner()
        {
            sr.sprite = displays[0];
        }
    public void UILoser()
        {
            sr.sprite = displays[1];
        }
}
}


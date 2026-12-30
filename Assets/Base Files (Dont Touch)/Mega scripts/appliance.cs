using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class appliance : MonoBehaviour
{
    private BoxCollider2D myBC;
    public MainScene mainScene;
    public MinigamesManager minigamesManager;
    [SerializeField] private Camera cameraOb;
    [SerializeField] private string sceneName;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        myBC = GetComponent<BoxCollider2D>();
  
    }

    // Update is called once per frame
    void Update()
    {
        if (myBC.OverlapPoint(cameraOb.ScreenToWorldPoint(Input.mousePosition)) && Input.GetKeyUp(KeyCode.Mouse0))
        {
            minigamesManager.nextMinigameBypass = 0;
            mainScene.spacePressedAction?.Invoke();
            mainScene.spacePressedAction = null;
        }
    }
}

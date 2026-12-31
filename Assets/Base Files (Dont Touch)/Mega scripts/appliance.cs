using System.Collections;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class appliance : MonoBehaviour
{
    private BoxCollider2D myBC;
    public MainScene mainScene;
    public MinigamesManager minigamesManager;
    public ScenesManager scenesManager;
    [SerializeField] private Camera cameraOb;
    [SerializeField] private int[] bypassNumber;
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
            Debug.Log("Clicked");

            minigamesManager.nextMinigameBypass = bypassNumber[Random.Range(0, bypassNumber.Length)];
            minigamesManager.StartMinigames();
           
            StartCoroutine(StartMiniGame());
        }
       
    }
    IEnumerator StartMiniGame()
    {
        yield return new WaitForSeconds(1f);
       
        
            mainScene.spacePressedAction?.Invoke();
            mainScene.spacePressedAction = null;
        
    }
}

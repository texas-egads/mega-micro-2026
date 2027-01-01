using System.Collections;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class appliance : MonoBehaviour
{
    [SerializeField] private Animator fader;
    private BoxCollider2D myBC;
    public MainScene mainScene;
    public MinigamesManager minigamesManager;
    public ScenesManager scenesManager;
    [SerializeField] private Camera cameraOb;
    [SerializeField] private int[] bypassNumber;
    private int index = 0;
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

            minigamesManager.nextMinigameBypass = bypassNumber[index];
            index++;
            if( index == bypassNumber.Length)
            {
                index = 0;
            }
            minigamesManager.StartMinigames();
           
            StartCoroutine(StartMiniGame());
        }
       
    }
    IEnumerator StartMiniGame()
    {
        fader.Play("black-fade-in");
        yield return new WaitForSeconds(1f);

      
        mainScene.spacePressedAction?.Invoke();
            mainScene.spacePressedAction = null;
       
       

    }
}

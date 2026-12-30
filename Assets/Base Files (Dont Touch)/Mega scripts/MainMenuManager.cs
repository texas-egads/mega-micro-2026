//using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;
using System.Drawing.Printing;




public class MainMenuManager : MonoBehaviour
{

    [SerializeField] private Animator fader;
    Image faderImage;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void PlayGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);  
    }

    public void StartGame()
    {
        StartCoroutine(FadeScenes("Main"));
    }

    public void OpenCredits()
    {
        print("Pressing Credit Button");
        StartCoroutine(FadeScenes("TestCredits"));

    }

    public void QuitGame()
    {
        Application.Quit();
    }

    IEnumerator FadeScenes(string Scene)
    {
        print("Fade in");
        faderImage = fader.GetComponent<Image>();
        faderImage.enabled = true;
        fader.Play("black-fade-in");
        yield return new WaitForSeconds(1);

        SceneManager.LoadScene(Scene);
    }

}

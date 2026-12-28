using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Drawing.Printing;

public class CreditManager : MonoBehaviour
{

    [SerializeField] private Animator fader;
    Image faderImage;

    /// <summary>
    /// Start is called on the frame when a script is enabled just before
    /// any of the Update methods is called the first time.
    /// </summary>
    void Start()
    {
        StartCoroutine(FadeOut());
    }
    
    IEnumerator FadeOut()
    {
        print("Fade out");
        faderImage = fader.GetComponent<Image>();
        fader.Play("black-fade-out");
        yield return new WaitForSeconds(1);
        faderImage.enabled = false;
    }



    
}

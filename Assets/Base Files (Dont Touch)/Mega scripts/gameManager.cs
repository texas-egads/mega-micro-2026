using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class gameManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private Animator fader;
    [SerializeField] private TextMeshProUGUI dayText;
    private Animator dayTextAnim;
    [SerializeField] private Image dayProgressBarImage;
    [SerializeField] private float daylength;
    [SerializeField] private TextMeshProUGUI quotaText;
    [SerializeField] private int[] quotaValues;
    [SerializeField] private BoxCollider2D cookTransitionCollider;
    [SerializeField] private BoxCollider2D plateTransitionCollider;
    [SerializeField] private Camera cameraOb;
    [SerializeField] private Animator cameraAnim;
    [SerializeField] private MinigamesManager minigamesManager;
    [SerializeField]
    private CustomerManager customerManager;
   private float dayProgress = 0;
    private int currentDay = 1;
    private int customersServed = 0;

    void Start()
    {
        if (customerManager == null) Debug.LogError("no CustomerManager given", this);
        dayTextAnim = dayText.GetComponent<Animator>();

        StartCoroutine(NextDay(currentDay));
    }

    // Update is called once per frame
    void Update()
    {
        if (cookTransitionCollider.OverlapPoint(cameraOb.ScreenToWorldPoint(Input.mousePosition)) && Input.GetKeyUp(KeyCode.Mouse0))
        {
            cameraAnim.Play("camera-down");
        }
        if (plateTransitionCollider.OverlapPoint(cameraOb.ScreenToWorldPoint(Input.mousePosition)) && Input.GetKeyUp(KeyCode.Mouse0))
        {
            cameraAnim.Play("camera-up");
            customerManager.DEBUGsubmitPlate();
        }
    }
    IEnumerator NextDay(int newDay)
    {
        if (newDay != 1)
        {
            fader.Play("black-fade-in");
            yield return new WaitForSeconds(1);
        }
        cameraAnim.Play("camera-up");
        dayText.text = "Day " + newDay;
        dayTextAnim.Play("day-fade-in");

        yield return new WaitForSeconds(2f);


        quotaText.text = "Quota: " + customersServed + "/" + quotaValues[currentDay - 1];



        dayTextAnim.Play("day-fade-out");
        yield return new WaitForSeconds(1);
        fader.Play("black-fade-out");
        yield return new WaitForSeconds(1);
        customerManager.Initialize();
        StartCoroutine(PassTime());
    }
    IEnumerator PassTime()
    {
        dayProgress = 0;
        dayProgressBarImage.fillAmount = 0;
        
        while (dayProgressBarImage.fillAmount < 1)
        {
            dayProgressBarImage.fillAmount = dayProgress / daylength;
            if (!minigamesManager.isMinigamePlaying)
            {
                dayProgress += Time.deltaTime;
            }
            
            yield return null;
        }
        currentDay += 1;
        StartCoroutine(NextDay(currentDay));
        yield return new WaitForSeconds(1);
        dayProgressBarImage.fillAmount = 0;
    }
}

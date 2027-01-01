using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.Apple;

public class Customer : MonoBehaviour
{
    static int customerInd = 0;

    [SerializeField] private SpriteRenderer bodyRenderer;
    [SerializeField] private SpriteRenderer faceRenderer;
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private String customerName = null;
    private CustomerState currentState;

    private Coroutine movement = null;

    private List<Food> requestedFoods;

    public void Initialize(CustomerData data)
    {
        // TODO: Use data on child components to make customers from data
        bodyRenderer.sprite = data.BodySprite;
        faceRenderer.sprite = data.FaceSprite;
        requestedFoods = data.FoodList;
        if (customerName == null) customerName = customerInd.ToString();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
    }

    public void MoveToTarget(Transform dest, CustomerState newState = CustomerState.IN_QUEUE)
    {
        if (dest == null)
        {
            Debug.LogError("destination required", this);
            return;
        }
        if (movement != null) StopCoroutine(movement);
        movement = StartCoroutine(movementRoutine(dest, newState));
    }

    public IEnumerator handleSubmit(List<Food> plate)
    {
        // TODO: Implement
        yield return new WaitForSeconds(3);
        
    }

    private IEnumerator movementRoutine(Transform dest, CustomerState newState)
    {
        while (dest != null && Vector3.SqrMagnitude(dest.position - transform.position) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(
            transform.position,
            dest.position,
            moveSpeed * Time.deltaTime);
            yield return null;
        }

        if (dest == null)
        {
            movement = null;
            yield break;
        }

        transform.position = dest.position;
        movement = null;
        changeState(newState);
    }

    private void changeState(CustomerState newState)
    {
        currentState = newState;
        Debug.LogFormat("Customer {0} switching to state {1}", customerName, newState);
        switch (newState)
        {
            case CustomerState.ORDERING:
                handleOrdering();
                break;
            case CustomerState.LEAVING:
                handleLeaving();
                break;
        }
    }

    private void handleOrdering()
    {
        // TODO: Implement
        Debug.LogFormat("Foods wanted: {0}", requestedFoods);
    }

    private void handleLeaving()
    {
        // TODO: Implement
        Destroy(gameObject);
    } 
}

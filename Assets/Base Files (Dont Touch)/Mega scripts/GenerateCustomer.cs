using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class GenerateCustomer : MonoBehaviour
{
    private static GenerateCustomer _instance;
    private void Awake()
    {
        if (_instance == null)
            _instance = this;
        else
        {
            Destroy(gameObject);
        }
    }

    //customization
    [Header("Character Creation Settings")]
    [SerializeField] private List<Sprite> bodySprites;
    [SerializeField] private List<Sprite> faceSprites;
    [SerializeField] private GameObject foodPrefab; // On instantiation, randomly chooses a food to make
    // This can be refactored to be data-driven if found to be easider TODO
    [SerializeField] private Transform customerStartPos;
    [SerializeField] private GameObject customerPrefab;
        
    public GameObject GenerateOneCustomer(int numberFoodRequested)
    {
            
        var foodList = new List<Food>();
        for (var i = 0; i < numberFoodRequested; i++)
        {
            Array foodArr = Enum.GetValues(typeof(Food));
            Food newFood = (Food)foodArr.GetValue(Random.Range(0, foodArr.Length));
            foodList.Add(newFood);
            // do something with the food idk man
        }
            
        var customerData = new CustomerData
        {
            BodySprite = bodySprites[Random.Range(0, bodySprites.Count)],
            FaceSprite = faceSprites[Random.Range(0, faceSprites.Count)],
            FoodList = foodList,
        };
        var customerObject = Instantiate(
        customerPrefab,
        customerStartPos.position,
        customerStartPos.rotation);
        Customer customer = customerObject.GetComponent<Customer>();
        if (customer == null)
        {
            Debug.LogError("Customer prefab needs a Customer component.", customerObject);
            Destroy(customerObject);
            return null;
        }

        customer.Initialize(customerData);
        return customerObject;
    }


}
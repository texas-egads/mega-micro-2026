using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CustomerManager : MonoBehaviour
{
    [SerializeField] private List<Transform> queuePositions;
    [SerializeField] private Transform exitPosition;
    [SerializeField] private GenerateCustomer customerGenerator;
    private Queue<Customer> _customers = null;
    private readonly List<Customer> _leavingCustomers = new List<Customer>();
    private bool _submissionInProgress = false;
    public void Initialize()
    {
        if (customerGenerator == null)
        {
            Debug.LogError("CustomerManager needs a GenerateCustomer reference.", this);
            return;
        }
        if (queuePositions.Count <= 0)
        {
            Debug.LogError("CustomerManager needs a non-negative queue length.", this);
            return;
        }
        _customers = new Queue<Customer>(queuePositions.Count);
        while (_customers.Count < queuePositions.Count) {
            int foodRequested = calculateFoodRequested();
            GameObject newCustomer = customerGenerator.GenerateOneCustomer(foodRequested);
            Customer customerScript = newCustomer.GetComponent<Customer>();
            _customers.Enqueue(customerScript);
            customerScript.MoveToTarget(
                queuePositions[_customers.Count-1],
                _customers.Count == 1 ? CustomerState.ORDERING : CustomerState.IN_QUEUE
            );
        }
    }

    public void Clear()
    {
        StopAllCoroutines();
        _submissionInProgress = false;

        if (_customers != null)
        {
            while (_customers.Count > 0)
            {
                Customer customer = _customers.Dequeue();
                if (customer != null)
                    Destroy(customer.gameObject);
            }
        }

        foreach (Customer customer in _leavingCustomers)
        {
            if (customer != null)
                Destroy(customer.gameObject);
        }

        _leavingCustomers.Clear();
    }

    public void submitPlate(List<Food> plate)
    {   
        if (_submissionInProgress || _customers == null || _customers.Count == 0)
            return;
        _submissionInProgress = true;
        StartCoroutine(SubmitPlateRoutine(plate));
    }

    private IEnumerator SubmitPlateRoutine(List<Food> plate)
    {
        Customer orderer = _customers.Peek();
        yield return orderer.handleSubmit(plate);

        // Make head leave
        _customers.Dequeue();
        _leavingCustomers.RemoveAll(customer => customer == null);
        _leavingCustomers.Add(orderer);

        // Append new customer TODO: Handle 15 second arrival timer in coroutine
        int foodRequested = calculateFoodRequested();
        GameObject newCustomer = customerGenerator.GenerateOneCustomer(foodRequested);
        Customer customerScript = newCustomer.GetComponent<Customer>();
        _customers.Enqueue(customerScript);

        // Move all customers together
        orderer.MoveToTarget(exitPosition, CustomerState.LEAVING);
        int slot = 0;
        foreach (Customer customer in _customers)
        {
            customer.MoveToTarget(
                queuePositions[slot],
                slot == 0 ? CustomerState.ORDERING : CustomerState.IN_QUEUE);

            slot++;
        }

        _submissionInProgress = false;
    }

    // TODO: Make this tied to day difficulty or some total request count per day instead of just a random amount
    private int calculateFoodRequested()
    {
        return Random.Range(1, 4);
    } 

    public void DEBUGsubmitPlate()
    {
        submitPlate(new List<Food>());
    }
}

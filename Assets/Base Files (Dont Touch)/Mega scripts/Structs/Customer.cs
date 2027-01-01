using System.Collections.Generic;
using UnityEngine;

public struct CustomerData
{
    internal Sprite BodySprite;
    internal Sprite FaceSprite;
    public List<Food> FoodList;
}

public enum CustomerState
{
    IN_QUEUE,
    ORDERING,
    LEAVING
}
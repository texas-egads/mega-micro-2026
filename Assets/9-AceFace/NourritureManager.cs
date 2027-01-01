using UnityEngine;
using System.Collections.Generic;
// using System.Linq;
// using System.Security.Policy;
// using System.Drawing;

namespace AceFace
{
    public class NourritureManager : MonoBehaviour
    {
        public ComboManager comboManager;
        public MotionManager motionManager;
        [System.Serializable]
        public class Ingredient
        {
            public string nom;
            public Sprite image;
        }

        [System.Serializable]
        public class Nourriture
        {
            public string nom;
            public string meal;
            public Sprite pic;
            public List<Ingredient> ingredients;
        }
        public List<Nourriture> dishes;
        public Nourriture dish;
        private string meal;
        private int breakfastCount;
        private int lunchCount;
        private int dinnerCount;

        List<T> MakeRecipe<T>(List<T> ingredients, int length)
        {
            List<T> recipe = new List<T>();
            while (recipe.Count < length && ingredients.Count > 0)
            {
                List<T> batch = new List<T>(ingredients);
                Mix(batch);
                
                int amount = Mathf.Min(batch.Count, length - recipe.Count);
                recipe.AddRange(batch.GetRange(0, amount));
            }
            Mix(recipe);
            return recipe;
        }

        void Mix<T>(List<T> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }

        void Start()
        {
            // Nourriture frenchToast = dishes[0];
            float difficulty = Managers.MinigamesManager.GetCurrentMinigameDifficulty();
            meal = difficulty < 0.33f ? "Breakfast" : difficulty < 0.67f ? "Lunch" : "Dinner";
            // breakfastCount = dishes.Count(d => d.meal == "Breakfast");
            // lunchCount = dishes.Count(d => d.meal == "Lunch");
            // dinnerCount = dishes.Count(d => d.meal == "Dinner");
            List<Nourriture> options = dishes.FindAll(d => d.meal == meal);
            dish = options[Random.Range(0, options.Count)];
            // Debug.Log($"Current Dish: {dish.nom}");

            List<Ingredient> recipe = MakeRecipe(dish.ingredients, comboManager.comboCount);
            // Debug.Log($"recipe: {recipe.Count}, ingredients: {dish.ingredients.Count}, combo: {comboManager.comboCount}");
            // Debug.Log(string.Join(", ", recipe.Select(i => i.nom)));

            motionManager.LineEmUp(recipe);
        }
    }
}


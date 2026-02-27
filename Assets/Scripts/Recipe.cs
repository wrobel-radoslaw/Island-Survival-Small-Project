using UnityEngine;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.IO.Enumeration;

[System.Serializable]

public class Ingredient
{
    public ItemsSO item;
    public int amount;
}

[CreateAssetMenu(fileName = "Recipe", menuName = "NewRecipe")]

public class Recipe : ScriptableObject
{
    public List<Ingredient> ingredients;
    public ItemsSO result;
    public int resultAmount = 1;
}

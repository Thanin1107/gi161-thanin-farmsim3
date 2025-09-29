using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    
    public Chicken chicken;
    public Cow cow;
    public Sheep sheep;

    
    public List<Animal> farmAnimals = new();

    private void OnValidate()
    {
        farmAnimals ??= new List<Animal>();
        farmAnimals.Clear();
        farmAnimals.Add(chicken);
        farmAnimals.Add(cow);
        farmAnimals.Add(sheep);
    }

    private void Start()
    {
        Debug.Log("*** Welcome to Happy Farm Sim ***");

        chicken.Init("Chicky");
        cow.Init("Milky");
        sheep.Init("Goaty");

        Debug.Log($"There are {farmAnimals.Count} animals living in the Happy Farm =");
        foreach (var a in farmAnimals) a.ShowStatus();

        foreach (var a in farmAnimals)
        {
            a.MakeSound();
            a.Feed(5);
        }

        cow.Feed(FoodType.Hay, 20);                      
        chicken.Feed(FoodType.Grain, 20);
        sheep.Feed(FoodType.Grass, 15);
        chicken.Feed(FoodType.RottenFood, 30);
        sheep.Feed(FoodType.AnimalFood, 10);          

        if (cow)
        {
            for (int i = 0; i < 5; i++) cow.Feed(FoodType.Hay, 30);
            cow.ShowStatus(); 
        }

        Debug.Log(cow.Produce());      
        Debug.Log(chicken.Produce());  
        Debug.Log(sheep.Produce());
    }
}

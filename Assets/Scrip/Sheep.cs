using UnityEngine;

public class Sheep : Animal
{
    private int wool = 0;
    public int Wool { get => wool; private set => wool = value; }

    private void Awake()
    {
        PreferredFood = FoodType.Grass;  
    }

    public override void MakeSound()
    {
        Debug.Log($"{Name} says Baa!");
        AdjustHappiness(+2);  
    }

    public override string Produce()
    {
        int produced = 0;
        if (Happiness >= 80) produced = 2;
        else if (Happiness >= 50) produced = 1;

        Wool += produced;
        string msg = $"{Name} produced {produced} wool. Total Wool: {Wool}";
        Debug.Log(msg);
        return msg;
    }
}
using UnityEngine;

public class Cow : Animal
{
    private int totalMilk = 0;
    public int TotalMilk { get => totalMilk; private set => totalMilk = value; }

    private void Awake()
    {
        PreferredFood = FoodType.Hay;
    }

    public override void MakeSound()
    {
        Debug.Log($"{Name} says Moo!");
        AdjustHappiness(+2);   
    }

    public override string Produce()
    {
        if (Happiness <= 70)
        {
            string msg = $"{Name} cannot produce milk (Happiness ≤ 70)";
            Debug.Log(msg);
            return msg;
        }

        int produced = Happiness / 10;
        TotalMilk += produced;
        string msg2 = $"{Name} produced {produced} Milk, Total: {TotalMilk}";
        Debug.Log(msg2);
        return msg2;
    }
}
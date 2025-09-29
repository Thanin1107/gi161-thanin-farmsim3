using UnityEngine;

public class Chicken : Animal
{
    private int eggs = 0;
    public int Eggs { get => eggs; private set => eggs = value; }

    private void Awake()
    {
        PreferredFood = FoodType.Grain;
    }

    public override void MakeSound()
    {
        Debug.Log($"{Name} says Ekk!");
        AdjustHappiness(+3);   // ✅ ใช้ตรง ๆ
    }

    public override string Produce()
    {
        int produced = 0;
        if (Happiness >= 80) produced = 3;
        else if (Happiness >= 51) produced = 2;

        Eggs += produced;
        string msg = $"{Name} produced {produced} eggs. Total Eggs: {Eggs}";
        Debug.Log(msg);
        return msg;
    }
}
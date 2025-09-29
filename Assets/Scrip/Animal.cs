using UnityEngine;

public abstract class Animal : MonoBehaviour
{
    protected const int MIN = 0;
    protected const int MAX = 100;

    private string name;
    private int hunger;
    private int happiness;

    public string Name { get => name; private set => name = value; }
    public int Hunger { get => hunger; private set => hunger = Mathf.Clamp(value, MIN, MAX); }
    public int Happiness { get => happiness; private set => happiness = Mathf.Clamp(value, MIN, MAX); }

    public FoodType PreferredFood { get; protected set; }

    public void Init(string name)
    {
        Name = name;
        Hunger = 50;
        Happiness = 50;
    }

    protected void AdjustHunger(int delta)
    {
        Hunger = Mathf.Clamp(Hunger + delta, MIN, MAX);
    }

    protected void AdjustHappiness(int delta)
    {
        Happiness = Mathf.Clamp(Happiness + delta, MIN, MAX);
    }

    public void Feed(int amount)
    {
        amount = Mathf.Max(0, amount);
        AdjustHunger(-amount);
        AdjustHappiness(+amount / 2);
        Debug.Log($"{Name} was fed {amount} units of generic food. Happiness: {Happiness}, Hunger: {Hunger}");
        ShowStatus();
    }

    public void Feed(FoodType food, int amount)
    {
        amount = Mathf.Max(0, amount);

        if (food == FoodType.RottenFood)
        {
            AdjustHappiness(-20);
            Debug.Log($"{Name} was fed RottenFood! Happiness decreased. Now: {Happiness}");
            ShowStatus();
            return;
        }

        if (food == PreferredFood)
        {
            AdjustHunger(-amount);
            AdjustHappiness(+15);
            Debug.Log($"{Name} ate favorite food: {food}. Happiness +15 → {Happiness}");
            ShowStatus();
            return;
        }

        Feed(amount); // fallback
    }

    public void ShowStatus()
    {
        Debug.Log($"{Name} → Hunger: {Hunger}, Happiness: {Happiness}, Prefers: {PreferredFood}");
    }

    public abstract void MakeSound();
    public abstract string Produce();
}
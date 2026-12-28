using System;
using System.Collections.Generic;

interface ICalorieSource
{
    int GetCalories();
}

abstract class FoodItem : ICalorieSource
{
    private static int nextId = 1;

    public int Id { get; }
    public string Name { get; private set; }
    public int CaloriesPer100 { get; private set; }

    protected FoodItem(string name, int caloriesPer100)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Brak nazwy produktu");
        if (caloriesPer100 < 0)
            throw new ArgumentException("Kalorie nie moga byc ujemne");

        Id = nextId++;
        Name = name;
        CaloriesPer100 = caloriesPer100;
    }

    public abstract int GetCalories();
    public abstract string GetInfo();
}

class SolidFood : FoodItem
{
    public int Grams { get; private set; }

    public SolidFood(string name, int grams, int caloriesPer100)
        : base(name, caloriesPer100)
    {
        if (grams <= 0)
            throw new ArgumentException("Waga musi byc wieksza od 0");

        Grams = grams;
    }

    public override int GetCalories()
    {
        return Grams * CaloriesPer100 / 100;
    }

    public override string GetInfo()
    {
        return $"{Name} ({Grams} g) - {GetCalories()} kcal";
    }
}

class Drink : FoodItem
{
    public int Milliliters { get; private set; }

    public Drink(string name, int milliliters, int caloriesPer100)
        : base(name, caloriesPer100)
    {
        if (milliliters <= 0)
            throw new ArgumentException("Objetosc musi byc wieksza od 0");

        Milliliters = milliliters;
    }

    public override int GetCalories()
    {
        return Milliliters * CaloriesPer100 / 100;
    }

    public override string GetInfo()
    {
        return $"{Name} ({Milliliters} ml) - {GetCalories()} kcal";
    }
}

class CalorieGoal
{
    public int Id { get; }
    public int Limit { get; private set; }

    public CalorieGoal(int id, int limit)
    {
        if (limit <= 0)
            throw new ArgumentException("Limit musi byc wiekszy od 0");

        Id = id;
        Limit = limit;
    }

    public void SetLimit(int newLimit)
    {
        if (newLimit <= 0)
            throw new ArgumentException("Limit musi byc wiekszy od 0");

        Limit = newLimit;
    }
}

class Meal : ICalorieSource
{
    private static int nextId = 1;
    private List<FoodItem> items = new List<FoodItem>();

    public int Id { get; }
    public string Name { get; private set; }

    public Meal(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Brak nazwy posilku");

        Id = nextId++;
        Name = name;
    }

    public void AddFood(FoodItem item)
    {
        if (item == null) return;
        items.Add(item);
    }

    public int GetCalories()
    {
        int sum = 0;
        foreach (var item in items)
        {
            sum += item.GetCalories();
        }
        return sum;
    }

    public void ShowMeal()
    {
        Console.WriteLine($"{Name}: {GetCalories()} kcal");
        foreach (var item in items)
        {
            Console.WriteLine($"- {item.GetInfo()}");
        }
    }
}

class DailyIntake : ICalorieSource
{
    private List<Meal> meals = new List<Meal>();

    public int Id { get; }
    public CalorieGoal Goal { get; }

    public DailyIntake(int id, CalorieGoal goal)
    {
        if (goal == null)
            throw new ArgumentNullException("goal");

        Id = id;
        Goal = goal;
    }

    public void AddMeal(Meal meal)
    {
        if (meal == null) return;
        meals.Add(meal);
    }

    public int GetCalories()
    {
        int sum = 0;
        foreach (var meal in meals)
        {
            sum += meal.GetCalories();
        }
        return sum;
    }

    public int GetRemaining()
    {
        return Goal.Limit - GetCalories();
    }

    public void ShowSummary()
    {
        foreach (var meal in meals)
        {
            meal.ShowMeal();
        }

        Console.WriteLine($"Calkowite spozycie: {GetCalories()} kcal / {Goal.Limit} kcal");
        int left = GetRemaining();
        if (left >= 0)
            Console.WriteLine($"Zostalo: {left} kcal");
        else
            Console.WriteLine($"Przekroczono o: {-left} kcal");
    }
}

class Program
{
    static void Main()
    {
        // 1. Tworzenie produktow
        FoodItem oats = new SolidFood("Platki owsiane", 80, 380);
        FoodItem banana = new SolidFood("Banan", 120, 89);
        FoodItem juice = new Drink("Sok pomaranczowy", 250, 45);
        FoodItem chicken = new SolidFood("Kurczak z ryzem", 300, 180);

        // 2. Tworzenie posilkow
        Meal breakfast = new Meal("Sniadanie");
        breakfast.AddFood(oats);
        breakfast.AddFood(banana);
        breakfast.AddFood(juice);

        Meal lunch = new Meal("Obiad");
        lunch.AddFood(chicken);

        // 3. Cel i dzienny bilans
        CalorieGoal goal = new CalorieGoal(1, 2000);
        DailyIntake today = new DailyIntake(1, goal);
        today.AddMeal(breakfast);
        today.AddMeal(lunch);

        today.ShowSummary();
    }
}

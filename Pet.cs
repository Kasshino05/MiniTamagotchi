using System;

class Pet
{
    public string Name { get; }
    public string Animal { get; }

    public int Hunger { get; private set; } = 50;
    public int Happiness { get; private set; } = 50;
    public int Energy { get; private set; } = 100;

    public string Emoji => Animal switch
    {
        "Cat" => "🐱",
        "Dog" => "🐶",
        "Rabbit" => "🐰",
        _ => "🐾"
    };

    public Pet(string name, string animal)
    {
        Name = name;
        Animal = animal;
    }

    public void Feed()
    {
        Console.WriteLine($"{Name} enjoyed the food!");
        Hunger -= 20;
    }

    public void Play()
    {
        if (Energy >= 15)
        {
            Console.WriteLine($"{Name} had fun playing!");
            Happiness += 20;
            Energy -= 15;
        }
        else
        {
            Console.WriteLine($"{Name} is too tired to play!");
        }
    }

    public void Sleep()
    {
        Console.WriteLine($"{Name} is sleeping...");
        Energy += 30;
    }

    public void Relax()
    {
        Console.WriteLine($"{Name} is relaxing.");
    }

    public void UpdateNeeds()
    {
        Hunger += 5;

        Hunger = Math.Clamp(Hunger, 0, 100);
        Happiness = Math.Clamp(Happiness, 0, 100);
        Energy = Math.Clamp(Energy, 0, 100);
    }
}
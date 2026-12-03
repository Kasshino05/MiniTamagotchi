
using System;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;

        Console.WriteLine("Welcome to MiniTamagotchi!");
        Console.WriteLine();

        Console.Write("Please enter a name for your pet: ");
        string petName = Console.ReadLine() ?? "";

        Console.WriteLine($"Hello, {petName}!");
        Console.WriteLine();

        string animal = ChooseAnimal();

        Pet pet = new Pet(petName, animal);

        Console.WriteLine();
        Console.WriteLine($"Congratulations! You adopted a {pet.Animal} named {pet.Name}!");
        Console.WriteLine();
        Console.WriteLine($"      {pet.Emoji}");
        Console.WriteLine($"   {pet.Name} the {pet.Animal}");

        ShowPersonality(pet);

        Console.WriteLine();
        ShowStatus(pet, false);

        RunGame(pet);
    }

    static string ChooseAnimal()
    {
        Console.WriteLine("Choose an animal to adopt:");
        Console.WriteLine("1. Cat");
        Console.WriteLine("2. Dog");
        Console.WriteLine("3. Rabbit");
        Console.WriteLine();

        string choice;

        do
        {
            Console.Write("Choose your pet (1-3): ");
            choice = Console.ReadLine() ?? "";

            if (choice != "1" && choice != "2" && choice != "3")
            {
                Console.WriteLine("Invalid choice! Please choose 1, 2 or 3.");
            }

        } while (choice != "1" && choice != "2" && choice != "3");

        return choice switch
        {
            "1" => "Cat",
            "2" => "Dog",
            "3" => "Rabbit",
            _ => throw new InvalidOperationException()
        };
    }

    static void ShowPersonality(Pet pet)
    {
        switch (pet.Animal)
        {
            case "Cat":
                Console.WriteLine($"{pet.Name} likes doing things their own way!");
                break;

            case "Dog":
                Console.WriteLine($"{pet.Name} loves attention and playing!");
                break;

            case "Rabbit":
                Console.WriteLine($"{pet.Name} is shy but loves gentle attention!");
                break;
        }
    }

    static void RunGame(Pet pet)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("What would you like to do?");
            Console.WriteLine("1. Feed your pet");
            Console.WriteLine("2. Play with your pet");
            Console.WriteLine("3. Let your pet sleep");
            Console.WriteLine("4. Do nothing");
            Console.WriteLine("5. Quit game");
            Console.WriteLine();

            Console.Write("Choose an action (1-5): ");
            string action = Console.ReadLine() ?? "";

            switch (action)
            {
                case "1":
                    pet.Feed();
                    break;

                case "2":
                    pet.Play();
                    break;

                case "3":
                    pet.Sleep();
                    break;

                case "4":
                    pet.Relax();
                    break;

                case "5":
                    Console.WriteLine($"Goodbye! Take care of {pet.Name}!");
                    return;

                default:
                    Console.WriteLine("Invalid choice! Please select an action between 1 and 5.");
                    continue;
            }

            pet.UpdateNeeds();
            ShowStatus(pet, true);
        }
    }

    static void ShowStatus(Pet pet, bool showReactions)
    {
        Console.WriteLine();
        Console.WriteLine($"--- {pet.Name}'s Status ---");
        Console.WriteLine($"Animal: {pet.Animal}");
        Console.WriteLine($"Hunger: {pet.Hunger}/100");
        Console.WriteLine($"Happiness: {pet.Happiness}/100");
        Console.WriteLine($"Energy: {pet.Energy}/100");

        if (!showReactions)
        {
            return;
        }

        if (pet.Hunger >= 80)
        {
            Console.WriteLine($"{pet.Name} is very hungry! Feed them!");
        }

        if (pet.Happiness <= 20)
        {
            Console.WriteLine($"{pet.Name} looks sad. Maybe you should play together!");
        }

        if (pet.Energy <= 20)
        {
            Console.WriteLine($"{pet.Name} is exhausted and needs some sleep!");
        }
    }
}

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

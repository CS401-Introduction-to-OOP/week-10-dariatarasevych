namespace Week10;

public class Menu
{
    private Party _party = new Party();

    private EventLog _event = new EventLog();

    public void Data()
    {
        _party.AddCharacter(new Character
            { Name = "Character1", Class = "Citizen", Level = 12, Health = 54, Gold = 123, State = "Active" });
        _party.AddCharacter(new Character
            { Name = "Character2", Class = "Traveller", Level = 6, Health = 87, Gold = 68, State = "Travel" });
        _party.AddCharacter(new Character
            { Name = "Character3", Class = "Warrior", Level = 27, Health = 99, Gold = 237, State = "Active" });
        _party.AddCharacter(new Character
            { Name = "Character4", Class = "Citizen", Level = 17, Health = 78, Gold = 45, State = "Active" });

        _event.AddEvent(new Event
        {
            MoveNumber = 1, Description = "Fight with Dragon", EventType = "Butle",
            ChangesInCharacteristics = "Dragon Slayer"
        });
        _event.AddEvent(new Event
        {
            MoveNumber = 2, Description = "Sell dish", EventType = "Trade", ChangesInCharacteristics = "Good trader"
        });
        _event.AddEvent(new Event
        {
            MoveNumber = 3, Description = "Go to the market", EventType = "Routine",
            ChangesInCharacteristics = "Just routine task"
        });
    }

    public void Run()
    {
        Data();
        bool running = true;

        while (running)
        {
            Console.Clear();
            Console.WriteLine("--ADVENTURE PARTY--");
            Console.WriteLine("1 - to show all history");
            Console.WriteLine("2 - to show active characters");
            Console.WriteLine("3 - party analise");
            Console.WriteLine("4 - to show Events");
            Console.WriteLine("5 - to group by class");
            Console.WriteLine("0 - exite");

            Console.Write("Chose your option: ");

            switch (Console.ReadLine())
            {
                case "1":
                    ShowAllParty();
                    break;
                case "2":
                    ShowActiveCharacters();
                    break;
                case "3":
                    ShowAnalise();
                    break;
                case "4":
                    ShowEvents();
                    break;
                case "5":
                    ShowGroupes();
                    break;
                case "0":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Invalid input");
                    break;
            }
            
            Console.WriteLine("Press any button to return to menu: ");
            Console.ReadKey();
        }
    }

    private void ShowAllParty()
    {
        Console.WriteLine("Party: ");
        foreach (var character in _party)
        {
            Console.WriteLine(character);
        }
    }

    private void ShowActiveCharacters()
    {
        Console.WriteLine("Active characters: ");
        foreach (var character in _party.GetActiveCharacters())
        {
            Console.WriteLine(character);
        }
    }

    private void ShowAnalise()
    {
        Console.WriteLine("Analise: ");

        Console.WriteLine($"Avarage Level: {_party.Average(ch => ch.Level)}");

        Console.WriteLine($"AllGold: {_party.Sum(ch => ch.Gold)}");

        var strongestCharacter = _party.OrderByDescending(ch => ch.Health).First();
        Console.WriteLine($"Strongest character: {strongestCharacter.Name}, Health: {strongestCharacter.Health}");
    }

    private void ShowEvents()
    {
        Console.WriteLine("All Events");

        foreach (var ev in _event)
        {
            Console.WriteLine(ev);
        }
    }

    private void ShowGroupes()
    {
        Console.WriteLine("Gropes by your class: ");

        var gropes = _party.GroupBy(ch => ch.Class);
        foreach (var group in gropes)
        {
            Console.WriteLine($"{group.Key} : {string.Join(", ", group.Select(ch => ch.Name))}");
        }
    }
}

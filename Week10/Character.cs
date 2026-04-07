namespace Week10;

public class Character
{
    public string Name { get; set; }
    public string Class { get; set; }
    public int Level { get; set; }
    public int Health { get; set; }
    public int Gold { get; set; }
    public string State { get; set; }

    public override string ToString()
    {
        return $"Name: {Name}, Class: {Class}, Level: {Level}, Health: {Health}, Gold: {Gold}, State: {State}";
    }
}
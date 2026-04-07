namespace Week10;

public class Event
{
    public int MoveNumber { get; set; }
    public string Description { get; set; }
    public string EventType { get; set; }
    public string ChangesInCharacteristics { get; set; }

    public override string ToString()
    {
        return
            $"Move number: {MoveNumber}, Description: {Description}, Event type: {EventType}, Changes in characteristics: {ChangesInCharacteristics}";
    }
}
using System.Collections;

namespace Week10;

public class EventLog : IEnumerable<Event>
{
    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
    
    private List<Event> _events = new List<Event>();
    
    public void AddEvent (Event ev)
    {
        _events.Add(ev);
    }

    public IEnumerator<Event> GetEnumerator()
    {
        foreach (var ev in _events.OrderBy(e => e.MoveNumber))
        {
            yield return ev;
        }
    }

    public IEnumerator<Event> GetEventByType(string type)
    {
        foreach (var ev in _events)
        {
            if (ev.EventType.Equals(type))
            {
                yield return ev;
            }
        }
    }
}
namespace App;

class Event
{
    public string Title;
    public DateTime Start;
    public DateTime End;

    public Event(string title, DateTime start, DateTime end)
    {
        Title = title;
        Start = start;
        End = end;
    }
}

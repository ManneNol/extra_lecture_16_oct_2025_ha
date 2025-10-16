namespace App;

class DateTimeExample
{
    public void Run()
    {
        List<Event> events = new();
        
        Event new_event = new("Projekthandledning & Undervisning", 
                              new(2025, 10, 16, 09, 0, 0),
                              new(2025, 10, 16, 16, 0, 0));
        
        Event new_event_2 = new("Arbete på plats", 
                              new(2025, 10, 17, 09, 0, 0),
                              new(2025, 10, 17, 15, 45, 0));
        
        events.Add(new_event);
        events.Add(new_event_2);
        
        foreach(Event e in events)
        {
            Console.WriteLine($"{e.Title} - start: {e.Start}, end: {e.End}, length: {e.End - e.Start}, is today: {e.Start.Date == DateTime.Today}");
        }
        
        
        Console.WriteLine("Todays appointments");
        foreach(Event e in events)
        {
            if(e.Start.Date == DateTime.Today)
            {
                Console.WriteLine($"{e.Title} - start: {e.Start.TimeOfDay}, end: {e.End.TimeOfDay}, length: {e.End - e.Start}");
            }
        }
    }
}

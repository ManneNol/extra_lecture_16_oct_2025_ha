namespace App;

class LINQExample
{
    static void Run()
    {
        List<User> users = new();
        
        users.Add(new("a","a"));
        users.Add(new("b","b"));
        users.Add(new("c","c"));
        users.Add(new("d","d"));
        users.Add(new("e","e"));
        
        User? active_user = users.Find(IsUserA); // predicate
        
        if(active_user != null)
        {
            Console.WriteLine(active_user.SSN);
        }
        
        active_user = null;
        Console.WriteLine("SSN:");
        string? ssn = Console.ReadLine();
        
        Console.WriteLine("Password:");
        string? password = Console.ReadLine();
        
        /*
        if(ssn != null && password != null)
        {
            foreach(User user in users)
            {
                if(user.SSN == ssn && user.Password == password)
                {
                    active_user = user;
                    break;
                }
            }
        }
        */
        
        if(ssn != null && password != null)
        {
            active_user = users.Find(user => user.SSN == ssn && user.Password == password);
        }
        
        if(active_user != null)
        {
            Console.WriteLine(active_user.SSN);
        }
    }

    static bool IsUserA(User user)
    {
        return user.SSN == "a" && user.Password == "a";
    }

}

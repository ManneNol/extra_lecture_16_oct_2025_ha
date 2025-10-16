using App;
using System.Diagnostics;

// bas 10 0-9 111 100*1 + 10* 1 + 1*1 
// bas 2 0-1 10 11 100
// bas 16 0-F 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, A, B, C, D, E, F 
//
// 0x10 = 16
// 0b110 = 6
// 0x20 = 32
// 0x100 = 256

/*
klar rep om filhantering
klar rep om enum

kort om datetime
(Lambdas) + predicates, i samband med LINQ (eller korta metoder i klasser)

Utforska att spara enums i en fil som hexadecimala värden
*/

// FileExample.Run();
// EnumExample.Run();
// DateTimeExample.Run();
// LINQExample.Run();

// Vid save av t.ex. permissions
// List<Enum> => List<int> => list<string(hex)>
//
// Vid load
// string[] => list<int> => list<Enum>

List<User> users = new();
LoadUsers(users, "users.save");

Debug.Assert(users.Count > 0);
Console.WriteLine(users[0].SSN);
Console.WriteLine(users[0].Password);

foreach(Permission permission in users[0].Permissions)
{
    Console.WriteLine(permission);
}

SaveUsers(users, "users.save");


// ----------------------


static void LoadUsers(List<User> users, string path)
{
    if(File.Exists(path))
    {
        string[] lines = File.ReadAllLines(path);
        foreach(string line in lines)
        {
            string[] data = line.Split(",");
            User user = new(data[0], data[1]);

            for(int i = 0; i < data[2].Length; i += 2)
            {
                string s = data[2].Substring(i, 2);
                int value = Convert.ToInt32(s, 16);
                Permission permission = (Permission)value;
                Debug.Assert(Enum.IsDefined<Permission>(permission));
                user.Permissions.Add(permission);
            }
            users.Add(user);
        }
    }
}

static void SaveUsers(List<User> users, string path)
{
    string[] lines_to_save = new string[users.Count];
    for(int i = 0; i < users.Count; ++i)
    {
        lines_to_save[i] = users[i].ToSaveString();
    }
    File.WriteAllLines(path, lines_to_save);
}







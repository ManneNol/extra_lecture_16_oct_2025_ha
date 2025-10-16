namespace App;

enum Permission
{
    UserAdd = 13,
    ViewUsers = 25,
}

record User(string SSN, string Password)
{
    public List<Permission> Permissions = new();

    public string ToSaveString()
    {
        string result = $"{SSN},{Password},";
        foreach(Permission permission in Permissions)
        {
            int permission_value = (int)permission;
            result += $"{permission_value.ToString("X2")}";
        }
        return result;
    }
}

/*
class User
{
    public string SSN;
    public string Password;

    public User(string ssn; string password)
    {
        SSN = ssn;
        Password = password;
    }
}
*/



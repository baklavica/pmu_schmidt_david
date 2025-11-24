namespace login;

public class UserService
{

    private static List<User> users = new List<User>
    {
        new User {Username = "david", Password = "12345678"}
    };

    public bool Correct(string username, string password)
    {
        return users.Any(user => user.Password == password && user.Username == username);
    }
    public bool AddUser(string username, string password)
    {
        if(users.Any(u => u.Username == username))
        {
            return false;
        }
        users.Add(new User { Username = username, Password = password });
        return true;
    }
}

public class User
{
    public string Username { get; set; }
    public string Password { get; set; }
}
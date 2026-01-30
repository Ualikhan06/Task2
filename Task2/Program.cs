class User
{
    public string name;
    public string email;
    public string role;
}
class UserManager
{
    public List<User> users = new List<User>();

    User Email(string email)
    {
        foreach (User u in users) if (u.email == email) return u;
        return null;
    }

    public void AddUser(User user)
    {
        if (user != null) users.Add(user);
    }

    public void RemoveUser(User user)
    {
        users.Remove(user);
    }

    public void UpdateUser(User user)
    {
        var email = Email(user.email);
        if (email != null)
        {
            email.name = user.name;
            email.role = user.role;
        }
    }
}
class ManagementUser
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        var managerUser = new UserManager();

        // добавление
        var user1 = new User { name = "User1", email = "User1@gmail.com", role = "User" };
        managerUser.AddUser(user1);
        Console.WriteLine("Added:" + managerUser.users[0].name);

        //Обновления
        managerUser.UpdateUser(new User { name = "Admin", email = "User1@gmail.com", role = "admin" }); ;
        Console.WriteLine("Updated:" + managerUser.users[0].name);

        //Удаление
        var UserDelete = managerUser.users[0];
        managerUser.RemoveUser(UserDelete);
        Console.WriteLine("пользователей:" + managerUser.users.Count);
    }
}

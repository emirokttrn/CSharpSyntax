namespace _12._1_OPPsecondlesson;

public abstract class User
{
    protected string username;

    protected string email;

    protected string password;

    protected DateTime birthday;

    public User(string username, string email, string password, DateTime birthday)
    {
        this.username = username;
        this.email = email;
        this.password = password;
        this.birthday = birthday;
    }
    public User()
    {
        
    }

    public virtual void UserDetails()
    {
        Console.WriteLine($"Username: {username} | Email: {email} | Password: {password} | Birthday: {birthday}");
        
    }
    
}
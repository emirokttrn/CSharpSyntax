using _12._1_OPPsecondlesson;

namespace _12._2_OPPsecondlesson.inhertianceChildClass;


public class UserAcount : User
{
private string role;

    public UserAcount(string username, string email, string password,DateTime birthday ,string role) 
        : base(username, email, password, birthday)
    {
     this.role = role;
    } 

    public override void UserDetails()
    {
        if (role.Trim().ToLower()== "admin" || role.Trim().ToLower() == "user")
        {
            Console.WriteLine("Admin hesabına giriş yapıldı");
            Console.WriteLine($"Username: {username} | Email: {email} | Password: {password} | Birthday: {birthday} | Role: {role}");
        }
        else if (role == null || role.Trim()==" ")
        {
            Console.WriteLine("Hata: Admin veya User bilgisi eksik");
            base.UserDetails();
        }
        else
        {
            Console.WriteLine("Hata: Geçersiz admin veya user bilgisi");
        }
    }
    
}
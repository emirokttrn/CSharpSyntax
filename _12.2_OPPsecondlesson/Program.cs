using _12._1_OPPsecondlesson;
using _12._2_OPPsecondlesson.inhertianceChildClass;

namespace _12_2_OPPsecondlesson;

internal class Program
{
    static void Main(string[] args)
    {
        UserAcount userAcount = new UserAcount("emir","okutturan@gmail.com","12345678",new DateTime(2004,01,21),"admin");
       userAcount.UserDetails();
       UserAcount userAcount1 = new UserAcount("emir","okutturan@gmail.com","12345678",new DateTime(2004,01,21),"");
userAcount1.UserDetails();
    }
}


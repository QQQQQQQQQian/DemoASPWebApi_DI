using DemoASPWebApi_DI.Data.Entities;
using DemoASPWebApi_DI.Data.Interfaces;

namespace DemoASPWebApi_DI.Data.Repos
{
    public class UserRepo : IUserRepo
    {
        private readonly UserContext _userContext;

        //Vi har injectat vår context via konstruktorn
        public UserRepo(UserContext userContext)
        {
            _userContext = userContext;
        }

        public List<User> GetAllUsers()
        {
            //Det EF gör åt oss på rad 24 är
            //1.Skapa en connection med databasen
            //2.Skapa ett anrop mot databasen
            //3.Kör koden select* from Users
            //4.Ta emot resultatet och mappar med en lista med User objekt


           return _userContext.Users.ToList();
        }
    }
}

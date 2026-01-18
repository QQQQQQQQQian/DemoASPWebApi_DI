using DemoASPWebApi_DI.Data.Entities;

namespace DemoASPWebApi_DI.Data.Interfaces
{
    public interface IUserRepo
    {
       List<User> GetAllUsers();

    }
}

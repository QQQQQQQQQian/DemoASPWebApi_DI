using DemoASPWebApi_DI.Data.Interfaces;
using DemoASPWebApi_DI.Data.Repos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;

namespace DemoASPWebApi_DI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        //Repo skall hanteras som en instansvariabel.Namnsätts med_ i namet. readonly innebär att den bara kan få ett värde via konstrutorn.
        private readonly IUserRepo _repo;

        //Här injectas repot via kontrutorn.Detta är möjligt eftersom vi har satt upp den som en tjänst i Program.cs
        public UserController(IUserRepo repo)
        {
            _repo = repo;
        }


        [HttpGet]
        public IActionResult GetUsers()
        {
           
            //Returnerar en lista med alla användare
            //Man skall inte gör så här utan använda Dependency Injection.Detta skapar en hård koppling. Man skall använda DI istället
            //UserRepo repo = new UserRepo();
            var users = _repo.GetAllUsers();
            
            return Ok(users);
        }
    }

}

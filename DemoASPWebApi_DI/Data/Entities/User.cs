using Microsoft.AspNetCore.Authentication.OAuth;
using System.ComponentModel.DataAnnotations;

namespace DemoASPWebApi_DI.Data.Entities
{
    public class User
    {
        //Detta kallas för en annotation. Styr hur tabellen i databasen skapas.
        //Detta blir en primärnyckel
        [Key]
        public int UserID { get; set; }

        [Required]
        [StringLength(50)]
        public string UserName { get; set; }


        [StringLength(60)]
        public string? Email { get; set; }

        [StringLength(40)]
        public string Phone { get; set; }



        public User(int userID, string userName, string email)
        {
            UserID = userID;
            UserName = userName;
            Email = email;
        }
    }
    

}

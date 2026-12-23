using System.ComponentModel.DataAnnotations;

namespace MyWebApi
{
    //In C#, types are written in PascalCase: Loguser (and the file should be named Loguser.cs)
    public class loguser
    {
        //[EmailAddress]
        public string email { get; set; }
      //  [Required]
        public string password { get; set; }
    }
}

namespace MyWebApi
{
    using System.ComponentModel.DataAnnotations;

    public class User
    {
       
       // [Required]
        //In C#, properties are written in PascalCase: FirstName. The data file stores the current names: if you rename them, set PropertyNameCaseInsensitive = true in the JsonSerializerOptions, so the existing file still loads
        public string firstName { get; set; }
      //  [Required]
        public string lastName { get; set; }
       // [EmailAddress]
        public string email { get; set; }
       // [Required]
        public string password { get; set; }
        public int id { get; set; }

    }
}

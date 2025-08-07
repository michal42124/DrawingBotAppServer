using System.ComponentModel.DataAnnotations;

namespace server.Models
{
    public class User
    {
            [Key] // מזהה ראשי
            public int Id { get; set; }

            public string FullName { get; set; }
    }
}

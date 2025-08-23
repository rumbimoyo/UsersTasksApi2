using System.ComponentModel.DataAnnotations;

namespace UsersTasksAPI.Models
{
    public class User
    {
        public User() { } 

        [Key]
        public int? UserID { get; set; }
    
        [Required]
        public string? Username { get; set; }

        [Required]
        public string? Email { get; set; }

        [Required]
        public string? Password { get; set; }

        public ICollection<UserTask> Tasks { get; set; }
    }
}


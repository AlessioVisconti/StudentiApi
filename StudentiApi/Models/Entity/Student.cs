using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentiApi.Models.Entity
{
    public class Student
    {
        //Id, Nome, Cognome, Email

        [Key]
        public Guid Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string LastName { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        public StudentProfile StudentProfile { get; set; }
    }
}

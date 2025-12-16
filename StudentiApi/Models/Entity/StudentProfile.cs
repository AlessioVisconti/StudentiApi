using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentiApi.Models.Entity
{
    public class StudentProfile
    {
        /*Bonus:  implementare una nuova entità relazionata con Student chiamata StudentProfile:public int Id { get; set; }*/
        [Key,ForeignKey("Student")]
        public Guid StudentId { get; set; } 

        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FiscalCode { get; set; }
        public DateTime BirthDate { get; set; }

       
        public Student Student { get; set; }
    }
}

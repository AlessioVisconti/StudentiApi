namespace StudentiApi.Models.Dto
{
    public class CreateStudentDto
    {
        
        public string Name { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }

       
        public string FiscalCode { get; set; }
        public DateTime BirthDate { get; set; }
    }
}

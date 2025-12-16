namespace StudentiApi.Models.Dto
{
    public class StudentResponseDto
    {
        public string Name { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public StudentProfileResponseDto StudentProfile { get; set; }
    }
}

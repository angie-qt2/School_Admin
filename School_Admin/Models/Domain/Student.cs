namespace School_Admin.Models.Domain
{
    public class Student
    {
        public Guid StudentId { get; set; }
        public string StudentNo { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public DateOnly Birthdate { get; set; }
        public string Email { get; set; }
    }
}

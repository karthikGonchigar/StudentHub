namespace StudentHub.Dto
{
    public class StudentDto
    {
        public int Id { get; set; }   

        public string Name { get; set; } = null!;
        public string Usn { get; set; } = null!;
        public string University { get; set; } = null!;
        public string Specialization { get; set; } = null!;
        public string Gender { get; set; } = null!;
    }
}

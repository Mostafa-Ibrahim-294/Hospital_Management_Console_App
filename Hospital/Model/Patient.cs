namespace Hospital.Model
{
    public class Patient
    {
        public int Id { get; set; }
        public FullName Name { get; set; } = null!;
        public string Gender { get; set; } = null!;
        public DateTime DateOfBirth { get; set; }
        public string PhoneNumber { get; set; } = null!;
        public string Address { get; set; } = null!;
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        public ICollection<Admission> Admissions { get; set; } = new List<Admission>();

    }
    public class FullName
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public override string ToString()
        {
            return $"{FirstName} {LastName}".Trim();
        }
    }
}

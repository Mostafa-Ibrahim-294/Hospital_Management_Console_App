namespace Hospital.Model
{
    public class Admission
    {
        public int Id { get; set; }
        public DateTime AdmissionDate { get; set; }
        public DateTime? DischargeDate { get; set; }
        public int PatientId { get; set; }
        public int RoomId { get; set; }
        public int DoctorId { get; set; }
        public Patient Patient { get; set; } = null!;
        public Room Room { get; set; } = null!;
        public Doctor Doctor { get; set; } = null!;
    }
}

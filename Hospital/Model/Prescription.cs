namespace Hospital.Model
{
    public class Prescription
    {
        public int Id { get; set; }
        public string Medication { get; set; } = null!;
        public string Dosage { get; set; } = null!;
        public string ? Notes { get; set; } 
        public int AppointmentId { get; set; }
        public Appointment Appointment { get; set; } = null!; 
    }

}

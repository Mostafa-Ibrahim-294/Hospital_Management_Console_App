using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hospital.Model
{
    public class Doctor
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Specialization { get; set; } = null!;
        public string? PhoneNumber { get; set; }
        public int DepartmentId { get; set; }
        public bool IsAvailable { get; set; }
        public Department Department { get; set; } = null!;
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        public ICollection<Admission> Admissions { get; set; } = new List<Admission>();


    }
}

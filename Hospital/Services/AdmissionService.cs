using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hospital.Data;
using Hospital.Model;


namespace Hospital.Services
{
    public class AdmissionService
    {
        private readonly AppDbContext _context;
        public AdmissionService(AppDbContext context)
        {
            this._context = context;
        }
        public void AdmitPatient(int doctorId , int patientId, DateTime admissionDate, DateTime dischargeDate)
        {
            var admission = _context.Admissions.FirstOrDefault(a => a.PatientId == patientId  && a.AdmissionDate.Date == admissionDate.Date);
            if(admission != null)
            {
                Console.WriteLine("An admission already exists for this patient on the same date.");
                return;
            }
            var room = _context.Rooms.FirstOrDefault(a => a.IsAvailable == true);
            if (room == null)
            {
                Console.WriteLine("No available rooms for admission.");
                return;
            }
            _context.Admissions.Add(new Admission
            {
                PatientId = patientId,
                DoctorId = doctorId,
                RoomId = room.Id,
                AdmissionDate = admissionDate,
                DischargeDate = dischargeDate
            });
            _context.SaveChanges();
        }

    }
}

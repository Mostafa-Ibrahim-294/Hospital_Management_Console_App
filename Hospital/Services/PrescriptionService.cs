using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hospital.Data;
using Hospital.Model;

namespace Hospital.Services
{
    public class PrescriptionService
    {
        private readonly AppDbContext _context;
        public PrescriptionService(AppDbContext context)
        {
            _context = context;
        }
        public void AddPrescription(string medication, string dosage, int appointmentId, string? notes)
        {
            _context.Prescriptions.Add(new Prescription
            {
                Medication = medication,
                Dosage = dosage,
                AppointmentId = appointmentId,
                Notes = notes
            });
            _context.SaveChanges();
        }
    public void ViewPrescriptionsPerAppointment()
        {
            var prescriptions = from a in _context.Appointments
                                join p in _context.Prescriptions on a.Id equals p.AppointmentId
                                into pres
                                from p in pres.DefaultIfEmpty()
                                select new
                                {
                                    PrescriptionId = p.Id,
                                    Medication = p.Medication,
                                    Dosage = p.Dosage,
                                    Notes = p.Notes,
                                    AppointmentDate = a.AppointmentDate,
                                    AppointmentTime = a.AppointmentTime
                                };
            foreach (var prescription in prescriptions)
            {
                Console.WriteLine($"Prescription ID: {prescription.PrescriptionId}, Medication: {prescription.Medication}, Dosage: {prescription.Dosage}, Notes: {prescription.Notes}, Appointment Date: {prescription.AppointmentDate}, Appointment Time: {prescription.AppointmentTime}");
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hospital.Data;
using Hospital.Model;

namespace Hospital.Services
{
    public class AppointmentService
    {
        private readonly AppDbContext _context;
        public AppointmentService(AppDbContext context)
        {
            _context = context;
        }
        public void AddAppointment(int patientId, int doctorId, DateTime appointmentDate, TimeSpan appointmentTime , Status status)
        {
            var appointment = _context.Appointments.FirstOrDefault(a => (a.PatientId == patientId || a.DoctorId == doctorId ) && a.AppointmentDate.Date == appointmentDate.Date);
            if (appointment != null)
            {
                Console.WriteLine("An appointment already exists for this patient or doctor on the same date.");
                return;
            }
            _context.Appointments.Add(new Appointment
            {
                PatientId = patientId,
                DoctorId = doctorId,
                AppointmentDate = appointmentDate,
                AppointmentTime = appointmentTime,
                IsConfirmed = status
            });
            _context.SaveChanges();
        }
        public void ViewAllAppointments()
        {
            var appointments = _context.Appointments.ToList();
            if (appointments.Count == 0)
            {
                Console.WriteLine("No appointments found.");
                return;
            }
            foreach (var appointment in appointments)
            {
                Console.WriteLine($"Appointment ID: {appointment.Id}, Patient ID: {appointment.PatientId}, Doctor ID: {appointment.DoctorId}, Date: {appointment.AppointmentDate}, Time: {appointment.AppointmentTime}");
            }
        }
        public void DeleteAppointment(int appointmentId)
        {
            var appointment = _context.Appointments.Find(appointmentId);
            if (appointment == null)
            {
                Console.WriteLine("Appointment not found.");
                return;
            }
            _context.Appointments.Remove(appointment);
            _context.SaveChanges();
            Console.WriteLine("Appointment deleted successfully.");
        }
        public void ChangeStatus(int appointmentId, Status newStatus)
        {
            var appointment = _context.Appointments.Find(appointmentId);
            if (appointment == null)
            {
                Console.WriteLine("Appointment not found.");
                return;
            }
            appointment.IsConfirmed = newStatus;
            _context.SaveChanges();
            Console.WriteLine("Appointment status updated successfully.");
        }
    }
}

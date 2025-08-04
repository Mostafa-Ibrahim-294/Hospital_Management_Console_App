using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hospital.Data;
using Hospital.Model;

namespace Hospital.Services
{
    public class PatientService
    {
        private readonly AppDbContext _context;
        public PatientService(AppDbContext context)
        {
            _context = context;
        }
        public void AddPatient(FullName fullName, string gender, DateTime dateofBirth, string phone
            , string address
            )
        {
            var patient = _context.Patients.FirstOrDefault(p => p.PhoneNumber == phone);
            if (patient != null)
            {
                Console.WriteLine("Patient with this phone number already exists.");
                return;
            }
            _context.Add(new Patient
            {
                Name = fullName,
                Gender = gender,
                DateOfBirth = dateofBirth
             ,
                Address = address,
                PhoneNumber = phone
            });
            _context.SaveChanges();
        }
        public void ViewAllPatients()
        {
            var patients = _context.Patients.ToList();
            if (patients.Count == 0)
            {
                Console.WriteLine("No patients found.");
                return;
            }
            foreach (var patient in patients)
            {
                Console.WriteLine($"{patient.Name} {patient.PhoneNumber}");
            }
        }
        public Patient FindPatientById(int id)
        {
            var patient = _context.Patients.Find(id);
            if (patient == null)
            {
                Console.WriteLine("Patient not found.");
            }
            return patient!;
        }
        public void DeletePatient(int id)
        {
            var patient = FindPatientById(id);
            if (patient == null)
            {
                Console.WriteLine("Patient not found.");
                return;
            }
            _context.Patients.Remove(patient);
            _context.SaveChanges();
            Console.WriteLine("Patient deleted successfully.");
        }
        public void UpdatePatient(int id, string PhoneNumber)
        {
            var patient = FindPatientById(id);
            if (patient == null)
            {
                Console.WriteLine("Patient not found.");
                return;
            }
            patient.PhoneNumber = PhoneNumber;
            _context.SaveChanges();
        }
    }
}

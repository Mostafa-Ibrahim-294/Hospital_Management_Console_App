using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hospital.Data;
using Hospital.Model;

namespace Hospital.Services
{
    public class DoctorServices
    {
        private readonly AppDbContext _context;
        public DoctorServices(AppDbContext context)
        {
            _context = context;
        }
        public void AddDoctor(string name, string specialty , string? phoneNumber , int deptId)
        {
            var doctor = new Doctor
            {
                Name = name,
                Specialization = specialty,
                PhoneNumber = phoneNumber,
                DepartmentId = deptId,
            };
            _context.Doctors.Add(doctor);
            _context.SaveChanges();
        }
        public void ViewAllDoctors()
        {
            var doctors = _context.Doctors.ToList();
            if (doctors.Count == 0)
            {
                Console.WriteLine("No doctors found.");
                return;
            }
            foreach (var doctor in doctors)
            {
                Console.WriteLine($"ID: {doctor.Id}, Name: {doctor.Name}, Specialization: {doctor.Specialization}, Phone: {doctor.PhoneNumber ?? "N/A"}, Department ID: {doctor.DepartmentId}, Available: {doctor.IsAvailable}");
            }
        }
        public void DeleteDoctor(int Id)
        {
            var doctor = _context.Doctors.Find(Id);
            if (doctor == null)
            {
                Console.WriteLine("Doctor not found.");
                return;
            }
            _context.Doctors.Remove(doctor);
            _context.SaveChanges();
            Console.WriteLine("Doctor deleted successfully.");
        }
        public void UpdateDoctor(int Id, string name, string specialization, string? phoneNumber, int departmentId)
        {
            var doctor = _context.Doctors.Find(Id);
            if (doctor == null)
            {
                Console.WriteLine("Doctor not found.");
                return;
            }
            doctor.Name = name;
            doctor.Specialization = specialization;
            doctor.PhoneNumber = phoneNumber;
            doctor.DepartmentId = departmentId;
            _context.SaveChanges();
            Console.WriteLine("Doctor updated successfully.");
        }
    }
}

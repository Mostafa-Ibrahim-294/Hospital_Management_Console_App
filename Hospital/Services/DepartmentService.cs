using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hospital.Model;
using Microsoft.EntityFrameworkCore;
using Hospital.Data;

namespace Hospital.Services
{
    public class DepartmentService
    {
        private readonly AppDbContext context;
        public DepartmentService(AppDbContext context)
        {
            this.context = context;
        }
        public void AddDepartment(string name)
        {
            // Logic to add a new department
            var dept = context.Departments.FirstOrDefault(p => p.Name == name);
            if (dept != null)
            {
                Console.WriteLine("Department already exists.");
                return;
            }
            context.Add(new Department { Name = name });
            context.SaveChanges();
        }
        public void UpdateDepartment(int id, string newName)
        {
            // Logic to update an existing department
            var dept = context.Departments.Find(id);
            if (dept == null)
            {
                Console.WriteLine("Department not found.");
                return;
            }
            dept.Name = newName;
            context.SaveChanges();

        }
        public void DeleteDepartment(int id)
        {
            // Logic to delete a department
            var dept = context.Departments.Find(id);
            if (dept == null)
            {
                Console.WriteLine("Department not found.");
                return;
            }
            context.Remove(dept);
            context.SaveChanges();

        }
        public void ViewAllDepartments()
        {
            // Logic to view all departments
            var departments = context.Departments.ToList();
            if (departments.Count == 0)
            {
                Console.WriteLine("No departments found.");
                return;
            }
            foreach (var dept in departments)
            {
                Console.WriteLine($"ID: {dept.Id}, Name: {dept.Name}");
            }
        }
    }
}

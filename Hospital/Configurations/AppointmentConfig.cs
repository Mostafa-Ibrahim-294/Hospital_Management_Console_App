using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hospital.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hospital.Configurations
{
    public class AppointmentConfig : IEntityTypeConfiguration<Appointment>
    {
        public void Configure(EntityTypeBuilder<Appointment> builder)
        {
            builder.ToTable("Appointments");
            builder.HasKey(a => a.Id);
            builder.Property(a => a.AppointmentDate)
                .HasColumnName("Date")
                .HasColumnType("DATETIME")
                .IsRequired();
          builder.Property(x => x.AppointmentTime)
                .HasColumnName("Time")
                .HasColumnType("TIME")
                .IsRequired();
            builder.Property(a => a.IsConfirmed)
                .HasConversion(
                x => x.ToString(),
                x => (Status)Enum.Parse(typeof(Status), x))
                .HasColumnName("Status")
                .HasColumnType("VARCHAR")
                .IsRequired()
                .HasMaxLength(20);
            builder.HasOne(a => a.Patient)
                .WithMany(x => x.Appointments)
                .HasForeignKey(a => a.PatientId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
            builder.HasOne(x => x.Doctor)
                .WithMany(d => d.Appointments)
                .HasForeignKey(a => a.DoctorId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
        }
    }
}

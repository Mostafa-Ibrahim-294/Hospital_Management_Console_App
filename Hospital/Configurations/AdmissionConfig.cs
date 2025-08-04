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
    public class AdmissionConfig : IEntityTypeConfiguration<Admission>
    {
        public void Configure(EntityTypeBuilder<Admission> builder)
        {
            builder.ToTable("Admissions");
            builder.HasKey(a => a.Id);
            builder.Property(a => a.AdmissionDate)
                .HasColumnName("AdmissionDate")
                .HasColumnType("DATETIME")
                .IsRequired();
            builder.Property(a => a.DischargeDate)
                .HasColumnName("DischargeDate")
                .HasColumnType("DATETIME")
                .IsRequired(false);
            builder.HasOne(a => a.Patient)
                .WithMany(p => p.Admissions)
                .HasForeignKey(a => a.PatientId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
            builder.HasOne(a => a.Doctor)
                .WithMany(d => d.Admissions)
                .HasForeignKey(a => a.DoctorId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
            builder.HasOne(a => a.Room)
                .WithMany(p => p.Admissions)
                .HasForeignKey(a => a.RoomId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
        }
    }
}

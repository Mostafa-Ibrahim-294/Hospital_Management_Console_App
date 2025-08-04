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
    public class DoctorConfig : IEntityTypeConfiguration<Doctor>
    {
        public void Configure(EntityTypeBuilder<Doctor> builder)
        {
            builder.ToTable("Doctors");
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnType("VARCHAR")
                .HasColumnName("Name");
            builder.Property(p => p.Specialization)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnType("VARCHAR")
                .HasColumnName("Specialization");
            builder.Property(p => p.PhoneNumber)
                .HasMaxLength(15)
                .HasColumnType("VARCHAR")
                .HasColumnName("PhoneNumber")
                .IsRequired(false);
            builder.HasOne(p => p.Department)
                .WithMany(d => d.Doctors)
                .HasForeignKey(p => p.DepartmentId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
            builder.HasIndex(x => x.PhoneNumber).IsUnique();
        }
    }
}

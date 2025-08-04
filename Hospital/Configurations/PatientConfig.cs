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
    public class PatientConfig : IEntityTypeConfiguration<Patient>
    {
        public void Configure(EntityTypeBuilder<Patient> builder)
        {
            builder.ToTable("Patients");
            builder.HasKey(p => p.Id);
            builder.OwnsOne(p => p.Name , 
                x => { x.Property(a => a.FirstName)
                    .HasColumnName("FName")
                    .HasColumnType("VARCHAR")
                    .HasMaxLength(50)
                    .IsRequired();
                    x.Property(a => a.LastName)
                        .HasColumnName("LName")
                        .HasColumnType("VARCHAR")
                        .HasMaxLength(50)
                        .IsRequired();
                    }
                );
            builder.Property(x => x.Gender)
                .HasColumnName("Gender")
                .HasColumnType("VARCHAR")
                .HasMaxLength(8)
                .IsRequired();
            builder.Property(x => x.DateOfBirth)
                .HasColumnName("DateOfBirth")
                .HasColumnType("DATE")
                .IsRequired();
            builder.Property(x => x.PhoneNumber)
                .HasColumnName("PhoneNumber")
                .HasColumnType("VARCHAR")
                .HasMaxLength(15)
                .IsRequired();
                
            builder.Property(x => x.Address)
                .HasColumnName("Address")
                .HasColumnType("VARCHAR")
                .HasMaxLength(200)
                .IsRequired();
            builder.HasIndex(x => x.PhoneNumber).IsUnique();
        }
    }
}

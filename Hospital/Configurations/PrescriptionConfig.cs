using Hospital.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hospital.Configurations
{
    public class PrescriptionConfig : IEntityTypeConfiguration<Prescription>
    {
        public void Configure(EntityTypeBuilder<Prescription> builder)
        {
            builder.HasKey(p => p.Id);
            builder.ToTable("Prescriptions");
            builder.Property(p => p.Medication)
                .IsRequired()
                .HasMaxLength(200)
                .HasColumnType("VARCHAR")
                .HasColumnName("Medication");
            builder.Property(p => p.Dosage)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnType("VARCHAR")
                .HasColumnName("Dosage");
            builder.Property(p => p.Notes)
                .HasColumnName("Notes")
                .HasColumnType("VARCHAR")
                .HasMaxLength(500)
                .IsRequired(false);
            builder.HasOne(p => p.Appointment)
                .WithMany(a => a.Prescriptions)
                .HasForeignKey(p => p.AppointmentId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();
        }
    }
}
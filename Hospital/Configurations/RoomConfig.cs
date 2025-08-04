using Hospital.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Hospital.Configurations
{
    public class RoomConfig : IEntityTypeConfiguration<Room>
    {
        public void Configure(EntityTypeBuilder<Room> builder)
        {
            builder.ToTable("Rooms");
            builder.HasKey(r => r.Id);
            builder.Property(r => r.Number)
                .IsRequired()
                .HasMaxLength(10)
                .HasColumnType("VARCHAR")
                .HasColumnName("RoomNumber");
            builder.Property(r => r.Type)
                .HasConversion(
                x => x.ToString(),
                x => (RoomType)Enum.Parse(typeof(RoomType), x))
                .IsRequired()
                .HasColumnName("Type")
                .HasColumnType("VARCHAR")
                .HasMaxLength(12);
        }
    }
}

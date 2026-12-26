using ClinicManagment.Entities.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicManagment.Configurations
{
    public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
    {
        public void Configure(EntityTypeBuilder<Appointment> builder)
        {
            builder.Property(a => a.Status).HasConversion<string>();

            builder.HasOne(a => a.Doctor).
                 WithMany(d => d.Appointments).
                 HasForeignKey(a => a.DoctorId).
                 OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.Patient).
                WithMany(p => p.Appointments).
                HasForeignKey(a => a.PatientId).
                OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(a => new { a.DoctorId, a.StartTime });
        }
    }
}

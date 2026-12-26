using ClinicManagment.Entities.Enums;

namespace ClinicManagment.Entities
{
    public class Patient:BaseEntity
    {
        public string FullName { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string? Email { get; set; } 
        public DateOnly DateOfBirth { get; set; } = default!;
        public Gender Gender { get; set; }
        public ICollection<Appointment> Appointments { get; set; } = new HashSet<Appointment>();
    }
}

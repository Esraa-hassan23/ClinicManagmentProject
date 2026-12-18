using ClinicManagment.Entities.Enums;

namespace ClinicManagment.DTOs.Patient
{
    public class CreatePatientDTO
    {
        public string FullName { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string? Email { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public Gender Gender { get; set; } = default!;
    }
}

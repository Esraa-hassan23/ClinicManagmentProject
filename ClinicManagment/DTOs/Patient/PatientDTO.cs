namespace ClinicManagment.DTOs.Patient
{
    public class PatientDTO
    {
        public int Id { get; set; }
        public string FullName { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string? Email { get; set; } 
        public DateOnly DateOfBirth { get; set; }
        public string Gender { get; set; } = default!;

    }
}

namespace ClinicManagment.DTOs.Doctor
{
    public class DoctorDTO
    {
        public int Id { get; set; }
        public string FullName { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string Title { get; set; } = default!;
        public int YearsOFExperience { get; set; }
        public int ClinicId { get; set; }
        public string ClinicName { get; set; } = default!;


    }
}

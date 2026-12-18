namespace ClinicManagment.DTOs.Clinic
{
    public class ClinicDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = default!;
        public string Speciality { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public string Location { get; set; } = default!;
        public bool IsActive { get; set; }
    }
}

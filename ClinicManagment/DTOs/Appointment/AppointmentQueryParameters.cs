namespace ClinicManagment.DTOs.Appointment
{
    public class AppointmentQueryParameters
    {
        public int? DoctorId { get; set; }
        public DateOnly? Date { get; set; }
    }
}

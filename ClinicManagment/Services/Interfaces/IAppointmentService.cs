using ClinicManagment.DTOs.Appointment;

namespace ClinicManagment.Services.Interfaces
{
    public interface IAppointmentService
    {
        Task<IEnumerable<AppointmentDTO>> SearchAsync(AppointmentQueryParameters query, CancellationToken ct = default!);

        Task<AppointmentDTO?> GetByIdAsync(int id, CancellationToken ct = default!);

        Task<AppointmentDTO> CreateAsync(CreateAppointmentDTO dto, CancellationToken ct = default!);

        Task<bool> CancelAsync(int id, CancellationToken ct = default!);

    }
}

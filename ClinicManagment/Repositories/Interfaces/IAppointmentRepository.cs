using ClinicManagment.Entities.Enums;

namespace ClinicManagment.Repositories.Interfaces
{
    public interface IAppointmentRepository : IGenericRepository<Appointment>
    {
        Task<bool> HasDoctorOverlapAsync(int doctorId, DateTime start, DateTime end, CancellationToken ct = default!);
        Task<Appointment?> GetAppointmentWithDetailsAsync(int Id, CancellationToken ct = default!);

        Task<IEnumerable<Appointment>> FilterSearchAsync(int? doctorId, DateOnly? startDate, CancellationToken ct = default!);
    }
}

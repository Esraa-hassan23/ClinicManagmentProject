using ClinicManagment.Entities;

namespace ClinicManagment.Repositories.Interfaces
{
    public interface IDoctorRepository :IGenericRepository<Doctor>
    {
        Task<string?> GetClinicName(int clinicId, CancellationToken ct = default!);

        Task<Doctor?> GetDoctorWithClinicAsync(int id, CancellationToken ct = default!);
    }
}

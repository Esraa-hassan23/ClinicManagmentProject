using ClinicManagment.DTOs.Clinic;

namespace ClinicManagment.Services.Interfaces
{
    public interface IClinicService
    {
        Task<IEnumerable<ClinicDTO>> GetAllClinicsAsync(CancellationToken ct = default!);

        Task<ClinicDTO?> GetClinicDetailsByIdAsync(int id, CancellationToken ct = default!);

        Task<ClinicDTO> AddClinicAsync(CreateClinicDTO dto, CancellationToken ct = default!);

        Task<bool> UodateClinicAsync(int id,UpdateClinicDTO dto, CancellationToken ct = default!);

        Task<bool> DeleteClinicAsync(int id, CancellationToken ct = default!);

        Task<bool> ChangeClinicStatusAsync(int id ,UpdateClinicStatusDTO status, CancellationToken ct = default!);
    }
}

using ClinicManagment.DTOs.Patient;

namespace ClinicManagment.Services.Interfaces
{
    public interface IPatientService
    {
        Task<IEnumerable<PatientDTO>> GetAllAsync(CancellationToken ct = default!);
        Task<PatientDTO?> GetByIdAsync(int id, CancellationToken ct = default!);
        Task<PatientDTO> CreateAsync(CreatePatientDTO dto, CancellationToken ct = default!);
        Task<bool> UpdateAsync(int id, UpdatePatientDTO dto, CancellationToken ct = default!);

        Task<bool> DeleteAsync(int id, CancellationToken ct = default!);
    }
}

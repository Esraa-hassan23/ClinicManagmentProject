using System.Linq.Expressions;
using ClinicManagment.DTOs.Doctor;

namespace ClinicManagment.Services.Interfaces
{
    public interface IDoctorService
    {
        Task<IEnumerable<DoctorDTO>> GetAllAsync(CancellationToken ct = default!);

        Task<DoctorDTO?> GetByIdAsync(int id, CancellationToken ct = default!);

        Task<DoctorDTO> CreateAsync(CreateDoctorDTO dto, CancellationToken ct = default!);
        Task<bool> UpdateAsync(int id, UpdateDoctorDTO dto, CancellationToken ct = default!);

        Task<bool> DeleteAsync(int id, CancellationToken ct = default!);

       
    }
}

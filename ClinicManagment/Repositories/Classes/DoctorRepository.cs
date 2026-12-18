using ClinicManagment.Context;
using ClinicManagment.Entities;
using ClinicManagment.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagment.Repositories.Classes
{
    public class DoctorRepository : GenericRepository<Doctor>, IDoctorRepository
    {
        

        public DoctorRepository(ClinicDbContext dbContext):base(dbContext)
        {
           
        }

        public async Task<string?> GetClinicName(int clinicId, CancellationToken ct = default)
        {


           var clinic = await _set.Where(d => d.ClinicId == clinicId)
        .Select(d => d.Clinic.Name)
        .FirstOrDefaultAsync(ct);
            
            return clinic is null ? null : clinic;
        }
    }
}

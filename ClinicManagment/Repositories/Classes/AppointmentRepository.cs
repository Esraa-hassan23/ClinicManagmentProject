using ClinicManagment.Context;
using ClinicManagment.Entities.Enums;
using ClinicManagment.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagment.Repositories.Classes
{
    public class AppointmentRepository : GenericRepository<Appointment> , IAppointmentRepository
    {
        public AppointmentRepository(ClinicDbContext DbContext) : base(DbContext) {}


        public async Task<bool> HasDoctorOverlapAsync(int doctorId, DateTime start, DateTime end, CancellationToken ct = default)
        {
            return await _set.AnyAsync(a =>
            a.DoctorId == doctorId &&
            a.Status == AppointmentStatus.Scheduled &&
            a.StartTime < end &&
            start < a.EndTime,
            ct
            );
            
        }

        public async Task<Appointment?> GetAppointmentWithDetailsAsync(int Id, CancellationToken ct = default)
        {
            return await _set.Include(a => a.Patient).
                Include(a => a.Doctor).
                ThenInclude(d => d.Clinic).
                FirstOrDefaultAsync(a => a.Id == Id);
        }

        public async Task<IEnumerable<Appointment>> FilterSearchAsync(int? doctorId, DateOnly? startDate, CancellationToken ct = default)
        {
            var query = _set.Include(a => a.Patient).
                Include(a => a.Doctor).
                ThenInclude(d => d.Clinic).AsNoTracking();

            if(doctorId is not null)
            {
                query = query.Where(a => a.DoctorId == doctorId);
            }

            if(startDate is not null)
            {
                var from = startDate.Value.ToDateTime(TimeOnly.MinValue);
                var to = from.AddDays(1);
                query = query.Where(a => a.StartTime >= from && a.StartTime < to);
            }

            return await query.OrderBy(a=>a.StartTime).ToListAsync(ct);

        }

       
       
    }
}

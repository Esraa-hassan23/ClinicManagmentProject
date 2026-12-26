using AutoMapper;
using ClinicManagment.DTOs.Appointment;
using ClinicManagment.Entities;
using ClinicManagment.Entities.Enums;
using ClinicManagment.Exceptions;
using ClinicManagment.Repositories.Interfaces;
using ClinicManagment.Services.Interfaces;

namespace ClinicManagment.Services.Classes
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepository _appointmentRepository;
        private readonly IDoctorRepository _doctorRepository;
        private readonly IGenericRepository<Patient> _patientRepository;
        private readonly IMapper _mapper;

        public AppointmentService(IAppointmentRepository appointmentRepository ,
            IDoctorRepository doctorRepository ,
            IGenericRepository<Patient> patientRepository,
            IMapper mapper
            )
        {
            _appointmentRepository = appointmentRepository;
            _doctorRepository = doctorRepository;
            _patientRepository = patientRepository;
            _mapper = mapper;
        }

        public async Task<bool> CancelAsync(int id, CancellationToken ct = default)
        {
            var appointment = await _appointmentRepository.GetDetailsByIdAsync(id, ct);

            if (appointment is null) return false;

            if (appointment.Status != Entities.Enums.AppointmentStatus.Scheduled)
                throw new ConflictException($"The Appointment is already {appointment.Status} , you can't Cancel it");

            if(appointment.StartTime <= DateTime.Now)
                throw new ConflictException($"The Appointment is already started , you can't Cancel it");

            appointment.Status = Entities.Enums.AppointmentStatus.Cancelled;
            var result = await _appointmentRepository.UpdateAsync(appointment, ct) > 0;

            return result;

        }

        public async Task<AppointmentDTO> CreateAsync(CreateAppointmentDTO dto, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetDoctorWithClinicAsync(dto.DoctorId, ct);
            if (doctor is null)
                throw new BadRequestException($"Doctor by this Id {dto.DoctorId} is Not Found");

            if(!await _patientRepository.AnyAsync(p=>p.Id == dto.PatientId,ct))
                throw new BadRequestException($"Patient by this Id {dto.PatientId} is Not Found");

            if (!doctor.Clinic.IsActive)
                throw new ConflictException($"Clinic {doctor.Clinic.Name} is Not active");

            var endTime = dto.StartTime.AddMinutes(dto.DurationMinutes);
            if(await _appointmentRepository.HasDoctorOverlapAsync(dto.DoctorId, dto.StartTime,endTime,ct))
                throw new ConflictException($"Doctor by this Id {dto.DoctorId} has an appointment at the same time");

            var appointment = _mapper.Map<Appointment>(dto);
            await _appointmentRepository.AddAsync(appointment, ct);

            var returnAppointment = await _appointmentRepository.GetAppointmentWithDetailsAsync(appointment.Id, ct);
            return _mapper.Map<AppointmentDTO>(appointment);


        }

        public async Task<AppointmentDTO?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var appointment = await _appointmentRepository.GetAppointmentWithDetailsAsync(id, ct);
            if (appointment is null)
                return null;

            return _mapper.Map<AppointmentDTO>(appointment);
        }

        public async Task<IEnumerable<AppointmentDTO>> SearchAsync(AppointmentQueryParameters query, CancellationToken ct = default)
        {
            var appointments = await _appointmentRepository.FilterSearchAsync(query.DoctorId, query.Date, ct);
            return _mapper.Map<IEnumerable<AppointmentDTO>>(appointments);
        }
    }
}

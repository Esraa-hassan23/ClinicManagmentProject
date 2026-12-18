using AutoMapper;
using ClinicManagment.DTOs.Patient;
using ClinicManagment.Entities;
using ClinicManagment.Exceptions;
using ClinicManagment.Repositories.Interfaces;
using ClinicManagment.Services.Interfaces;

namespace ClinicManagment.Services.Classes
{
    public class PatientService : IPatientService
    {
        private readonly IMapper _mapper;
        private readonly IGenericRepository<Patient> _patientRepository;


        public PatientService(IGenericRepository<Patient> patientRepository, IMapper mapper)
        {
            _patientRepository = patientRepository;
            _mapper = mapper;
        }


        public async Task<PatientDTO> CreateAsync(CreatePatientDTO dto, CancellationToken ct = default)
        {
            if (await _patientRepository.AnyAsync(p => p.Phone == dto.Phone, ct))
                throw new ConflictException($"this Phone Number{dto.Phone} is already Exists");

            var patient = _mapper.Map<Patient>(dto);
            await _patientRepository.AddAsync(patient, ct);

            return _mapper.Map<PatientDTO>(patient);
        }

        public async Task<bool> UpdateAsync(int id, UpdatePatientDTO dto, CancellationToken ct = default)
        {
            var patient = await _patientRepository.GetDetailsByIdAsync(id, ct);
            if (patient is null) return false;

            if(await _patientRepository.AnyAsync(p=>p.Phone == patient.Phone && p.Id != patient.Id,ct))
                throw new ConflictException($"this Phone Number{dto.Phone} is already Exists");

            _mapper.Map(dto, patient);
            var result = await _patientRepository.UpdateAsync(patient, ct) > 0;
            return result; 
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var patient = await _patientRepository.GetDetailsByIdAsync(id, ct);
            if (patient is null) return false;

            var result = await _patientRepository.DeleteAsync(patient, ct) > 0;
            return result;
        }

        public async Task<IEnumerable<PatientDTO>> GetAllAsync(CancellationToken ct = default)
        {
            var patients = await _patientRepository.GetAllAsync(ct);

           return _mapper.Map<IEnumerable<PatientDTO>>(patients);
        }

        public async Task<PatientDTO?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var patient = await _patientRepository.GetDetailsByIdAsync(id, ct);
            if (patient is null) return null;

            return _mapper.Map<PatientDTO>(patient);
           

        }


    }
}

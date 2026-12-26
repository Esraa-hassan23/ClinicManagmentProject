using AutoMapper;
using ClinicManagment.DTOs.Doctor;
using ClinicManagment.DTOs.Patient;
using ClinicManagment.Entities;
using ClinicManagment.Exceptions;
using ClinicManagment.Repositories.Interfaces;
using ClinicManagment.Services.Interfaces;

namespace ClinicManagment.Services.Classes
{
    public class DoctorService : IDoctorService
    {
        private readonly IDoctorRepository _doctorRepository;
        private readonly IMapper _mapper;
        private readonly IGenericRepository<Clinic> _clinicRepo;

        public DoctorService(IDoctorRepository doctorRepository,IMapper mapper,
            IGenericRepository<Clinic> clinicRepo)
        {
            _doctorRepository = doctorRepository;
            _mapper = mapper;
            _clinicRepo = clinicRepo;
        }

        public async Task<DoctorDTO> CreateAsync(CreateDoctorDTO dto, CancellationToken ct = default)
        {

            var IsClinicExist = await _clinicRepo.AnyAsync(c => c.Id == dto.ClinicId,ct);

            if (!IsClinicExist) 
                throw new ConflictException($"this clinic Id -> {dto.ClinicId} is Not Exist!!!");
            
            if (await _doctorRepository.AnyAsync(d => d.Phone == dto.Phone))
                throw new ConflictException($"Duplication in phone Number {dto.Phone} is Not Allowed");

            if (await _doctorRepository.AnyAsync(d => d.Email == dto.Email))
                throw new ConflictException($"Duplication in Email Number {dto.Email} is Not Allowed");


            var doctor = _mapper.Map<Doctor>(dto);

            await _doctorRepository.AddAsync(doctor, ct);

            var clinicName = await _doctorRepository.GetClinicName(
                doctor.ClinicId, ct); 

            var result = _mapper.Map<DoctorDTO>(doctor);

            result.ClinicName = clinicName!;

            return result;

        }

        public async Task<bool> UpdateAsync(int id, UpdateDoctorDTO dto, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetDetailsByIdAsync(id, ct);

            if (doctor is null) return false;

            var IsClinicExist = await _clinicRepo.AnyAsync(c => c.Id == dto.ClinicId, ct);
            if (!IsClinicExist)
                throw new ConflictException($"this clinic Id -> {dto.ClinicId} is Not Exist!!!");

            if (await _doctorRepository.AnyAsync(d => d.Phone == dto.Phone && d.Id != doctor.Id))
                throw new ConflictException($"Duplication in phone Number {dto.Phone} is Not Allowed");

            if (await _doctorRepository.AnyAsync(d => d.Email == dto.Email && d.Id != doctor.Id))
                throw new ConflictException($"Duplication in Email Number {dto.Email} is Not Allowed");

            _mapper.Map(dto, doctor);
            var result = await _doctorRepository.UpdateAsync(doctor, ct) > 0;
            return result;

         

        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetDetailsByIdAsync(id, ct);

            if (doctor is null) return false;

            var result = await _doctorRepository.DeleteAsync(doctor, ct) > 0;
            return result;

        }

        public async Task<IEnumerable<DoctorDTO>> GetAllAsync(CancellationToken ct = default)
        {
            var doctors = await _doctorRepository.GetAllAsync(ct);
           var result = _mapper.Map<IEnumerable<DoctorDTO>>(doctors);
            foreach(var doc in result)
            {
                doc.ClinicName = await _doctorRepository.GetClinicName(doc.ClinicId, ct) ?? null!;
            }
            return result;
        }

        public async Task<DoctorDTO?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var doctor = await _doctorRepository.GetDetailsByIdAsync(id, ct);

            if (doctor is null) return null;

            var result = _mapper.Map<DoctorDTO>(doctor);
            result.ClinicName = await _doctorRepository.GetClinicName(doctor.ClinicId, ct) ?? null!;
            return result;
        }

       
    }
}

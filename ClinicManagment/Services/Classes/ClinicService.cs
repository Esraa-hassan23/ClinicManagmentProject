using AutoMapper;
using ClinicManagment.DTOs.Clinic;
using ClinicManagment.Entities;
using ClinicManagment.Exceptions;
using ClinicManagment.Repositories.Interfaces;
using ClinicManagment.Services.Interfaces;

namespace ClinicManagment.Services.Classes
{
    public class ClinicService : IClinicService
    {
        private readonly IGenericRepository<Doctor> _doctorRepo;

        public IGenericRepository<Clinic> _ClinicRepository { get; }
        public IMapper _Mapper { get; }
        public ClinicService(IGenericRepository<Clinic> clinicRepository, IMapper mapper,
            IGenericRepository<Doctor> doctorRepo)
        {
            _ClinicRepository = clinicRepository;
            _Mapper = mapper;
            _doctorRepo = doctorRepo;
        }

        public async Task<IEnumerable<ClinicDTO>> GetAllClinicsAsync(CancellationToken ct = default)
        {

            var clinics = await _ClinicRepository.GetAllAsync(ct);

            return _Mapper.Map<IEnumerable<ClinicDTO>>(clinics);
        }

        public async Task<ClinicDTO?> GetClinicDetailsByIdAsync(int id, CancellationToken ct = default)
        {
            var clinic = await _ClinicRepository.GetDetailsByIdAsync(id, ct);
            if (clinic is null) return null;

            return _Mapper.Map<ClinicDTO>(clinic);
        }

        public async Task<ClinicDTO> AddClinicAsync(CreateClinicDTO dto, CancellationToken ct = default)
        {

            if (await _ClinicRepository.AnyAsync(c => c.Name == dto.Name ,ct))
                throw new ConflictException("Duplication in Clinic Name is Not Allowed");

            var clinic = _Mapper.Map<Clinic>(dto);
            await _ClinicRepository.AddAsync(clinic, ct);
            return _Mapper.Map<ClinicDTO>(clinic);

        }

        public async Task<bool> UodateClinicAsync(int id, UpdateClinicDTO dto, CancellationToken ct = default)
        {
            var clinic = await _ClinicRepository.GetDetailsByIdAsync(id, ct);

            if (clinic is null) return false;

            if (await _ClinicRepository.AnyAsync(c => c.Name == dto.Name && c.Id != id,ct))
                throw new ConflictException("Duplication in Clinic Name is Not Allowed");

            _Mapper.Map(dto, clinic);
            var result = await _ClinicRepository.UpdateAsync(clinic, ct) > 0;
            return result;

        }
        public async Task<bool> DeleteClinicAsync(int id, CancellationToken ct = default)
        {
            var clinic = await _ClinicRepository.GetDetailsByIdAsync(id, ct);

            if (clinic is null) return false;

            var isDoctorsExist = await _doctorRepo.AnyAsync(d => d.ClinicId == clinic.Id);
            if (isDoctorsExist)
            {
                throw new ConflictException("You can't delete clinic that still have doctors worked on");

            }


            var result = await _ClinicRepository.DeleteAsync(clinic, ct) > 0;
            return result;

        }

        public async Task<bool> ChangeClinicStatusAsync(int id, UpdateClinicStatusDTO status, CancellationToken ct = default)
        {
            var clinic = await _ClinicRepository.GetDetailsByIdAsync(id, ct);

            if (clinic is null) return false;

            clinic.IsActive = status.IsActive;
            var result = await _ClinicRepository.UpdateAsync(clinic, ct) > 0;
            return result;
        }





    }
}

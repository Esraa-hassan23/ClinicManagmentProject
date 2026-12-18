using AutoMapper;
using ClinicManagment.DTOs.Clinic;
using ClinicManagment.DTOs.Doctor;
using ClinicManagment.DTOs.Patient;
using ClinicManagment.Entities;

namespace ClinicManagment.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            ClinicMapping();
            PatientMapping();
            DoctorMapping();
        }

        private void ClinicMapping()
        {
            CreateMap<Clinic, ClinicDTO>();
            CreateMap<CreateClinicDTO, Clinic>();
            CreateMap<UpdateClinicDTO, Clinic>();
        }

        private void PatientMapping()
        {
            CreateMap<Patient, PatientDTO>();
            CreateMap<CreatePatientDTO, Patient>();
            CreateMap<UpdatePatientDTO, Patient>();

        }

        private void DoctorMapping()
        {

            CreateMap<Doctor, DoctorDTO>();
            CreateMap<DoctorDTO, Doctor>();
            CreateMap<CreateDoctorDTO, Doctor>();
            CreateMap<UpdateDoctorDTO, Doctor>();
        }
    }
}

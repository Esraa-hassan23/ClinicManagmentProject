using AutoMapper;
using ClinicManagment.DTOs.Appointment;
using ClinicManagment.DTOs.Clinic;
using ClinicManagment.DTOs.Doctor;
using ClinicManagment.DTOs.Patient;
using ClinicManagment.Entities;
using ClinicManagment.Entities.Enums;

namespace ClinicManagment.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            ClinicMapping();
            PatientMapping();
            DoctorMapping();
            AppointmentMapping();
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

        private void AppointmentMapping()
        {
            CreateMap<Appointment, AppointmentDTO>().
                ForMember(dest => dest.DoctorName,
                opt => opt.MapFrom(src => src.Doctor.FullName)).
                 ForMember(dest => dest.ClinicName,
                opt => opt.MapFrom(src => src.Doctor.Clinic.Name)).
                 ForMember(dest => dest.PatientName,
                opt => opt.MapFrom(src => src.Patient.FullName));

            CreateMap<CreateAppointmentDTO, Appointment>().
                ForMember(dest => dest.EndTime, 
                opt => opt.MapFrom(src => src.StartTime.AddMinutes(src.DurationMinutes)));


        }
    }
}

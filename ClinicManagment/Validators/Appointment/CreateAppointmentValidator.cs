using ClinicManagment.DTOs.Appointment;
using FluentValidation;

namespace ClinicManagment.Validators.Appointment
{
    public class CreateAppointmentValidator : AbstractValidator<CreateAppointmentDTO>
    {
        private static readonly int[] AllowedDuration = [15, 30, 45, 60];
        public CreateAppointmentValidator()
        {
            RuleFor(a => a.DoctorId).GreaterThan(0);

            RuleFor(a => a.PatientId).GreaterThan(0);

            RuleFor(a => a.StartTime).GreaterThan(_ => DateTime.Now).
                WithMessage("The Appointment must start in the future");

            RuleFor(a => a.DurationMinutes).
                Must(d => AllowedDuration.Contains(d)).
                WithMessage("Duration Minutes must be between (15-30-45-60) mins");
        }
    }
}

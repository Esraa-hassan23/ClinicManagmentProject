using ClinicManagment.DTOs.Patient;
using FluentValidation;

namespace ClinicManagment.Validators.Patients
{
    public class CreatePatientDtoValidator :AbstractValidator<CreatePatientDTO>
    {
        public CreatePatientDtoValidator()
        {

            RuleFor(p => p.FullName).NotEmpty().Length(3, 100);

            RuleFor(p => p.Phone).NotEmpty().
                Matches(@"^(010|011|012|015)/d{8}$").
                WithMessage("Enter a Valid Egyption Number");

            RuleFor(p => p.Email).
                EmailAddress().
                MaximumLength(100).
                When(p => !string.IsNullOrEmpty(p.Email));

            RuleFor(p => p.DateOfBirth).
                LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.Now)).
                WithMessage("You can't insert Future Date");

            RuleFor(p => p.Gender).
                IsInEnum();
        }
    }
}

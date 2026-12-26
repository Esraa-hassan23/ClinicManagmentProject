using ClinicManagment.DTOs.Patient;
using ClinicManagment.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagment.Controllers
{
   
    public class PatientsController : ApiBaseController
    {
        private readonly IPatientService _patientService;
        private readonly IValidator<CreatePatientDTO> _createPatientDtoValidator;
        private readonly IValidator<UpdatePatientDTO> _updatePatientDtoValidator;

        public PatientsController(IPatientService patientService,
            IValidator<CreatePatientDTO> CreatePatientDtoValidator,
            IValidator<UpdatePatientDTO> UpdatePatientDtoValidator)
        {
            _patientService = patientService;
            _createPatientDtoValidator = CreatePatientDtoValidator;
            _updatePatientDtoValidator = UpdatePatientDtoValidator;
        }
        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<PatientDTO>>> GetAll(CancellationToken ct = default!)
       => Ok(await _patientService.GetAllAsync(ct));


        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<PatientDTO>> GetById(int id, CancellationToken ct = default!)
        {
            var patient = await _patientService.GetByIdAsync(id, ct);
            if (patient is null) { return NotFound(); }

            return Ok(patient);
        }

        [HttpPost]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<PatientDTO>> Create(CreatePatientDTO dto, CancellationToken ct = default!)
        {
            var result = await _createPatientDtoValidator.ValidateAsync(dto, ct);
            if (!result.IsValid)
                return ValidationProblem(ToModelDictionary(result));

            var patient = await _patientService.CreateAsync(dto, ct);
            return CreatedAtAction(nameof(GetById), new { id = patient.Id }, patient);

        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
        public async Task<IActionResult> Update(int id , UpdatePatientDTO dto ,CancellationToken ct= default!)
        {

            var validationResult = await _updatePatientDtoValidator.ValidateAsync(dto, ct);
            if(!validationResult.IsValid)
                return ValidationProblem(ToModelDictionary(validationResult));

            var result = await _patientService.UpdateAsync(id, dto, ct);

            return result ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]

        public async Task<IActionResult> Delete(int id, CancellationToken ct = default!)
            => await _patientService.DeleteAsync(id, ct) ? NoContent() : NotFound();
    }
}

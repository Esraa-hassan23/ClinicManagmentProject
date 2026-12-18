using ClinicManagment.DTOs.Clinic;
using ClinicManagment.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace ClinicManagment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ProducesResponseType(typeof(ProblemDetails),StatusCodes.Status500InternalServerError)]
    public class ClinicsController : ControllerBase
    {
        public IClinicService _ClinicService { get; }

        public ClinicsController(IClinicService clinicService)
        {
            _ClinicService = clinicService;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ClinicDTO>>> GetAll(CancellationToken ct = default!)
        => Ok(await _ClinicService.GetAllClinicsAsync(ct));


        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ClinicDTO>> GetById(int id, CancellationToken ct = default)
        {
            var clinic = await _ClinicService.GetClinicDetailsByIdAsync(id, ct);
            if (clinic is null) return NotFound();
            return Ok(clinic);
        }

        [HttpPost]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<ClinicDTO>> Create(CreateClinicDTO dto, CancellationToken ct = default!)
        {
            var clinic = await _ClinicService.AddClinicAsync(dto, ct);
            return CreatedAtAction(nameof(GetById), new { id = clinic.Id }, clinic);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(int id, UpdateClinicDTO dto, CancellationToken ct = default!)
          => await _ClinicService.UodateClinicAsync(id, dto, ct) ? NoContent() : NotFound();

        [HttpPatch("{id:int}/status")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ValidationProblemDetails),StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ChangeStatus(int id, UpdateClinicStatusDTO dto, CancellationToken ct = default!)
            => await _ClinicService.ChangeClinicStatusAsync(id, dto, ct) ? NoContent() : NotFound();

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(int id, CancellationToken ct = default!)
            => await _ClinicService.DeleteClinicAsync(id, ct) ? NoContent(): NotFound();

    }
}

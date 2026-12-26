using FluentValidation.Results;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ClinicManagment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public class ApiBaseController : ControllerBase
    {
    

    [NonAction]
        public ModelStateDictionary ToModelDictionary(ValidationResult result)
        {
            var modelStateDic = new ModelStateDictionary();
            foreach (var error in result.Errors)
            {
                modelStateDic.AddModelError(error.PropertyName, error.ErrorMessage);

            }
            return modelStateDic;
        } 
    
    
    }
}

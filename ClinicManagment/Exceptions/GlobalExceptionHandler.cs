using Microsoft.AspNetCore.Diagnostics;

namespace ClinicManagment.Exceptions
{
    public class GlobalExceptionHandler : IExceptionHandler
    {
        public async  ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
        {
            IResult result;
            if (exception is AppException appexc)
            {
                result = Results.Problem(
                    detail: appexc.Message,
                    statusCode: appexc.StatusCode,
                    instance: httpContext.Request.Path
                    );
            }
            else
            {
                 result = Results.Problem(
                    detail: "Unexpexted Error Happened",
                    statusCode: StatusCodes.Status500InternalServerError,
                    instance: httpContext.Request.Path
                    );
            }
            await result.ExecuteAsync(httpContext);

            return true;
           
        }
    }
}

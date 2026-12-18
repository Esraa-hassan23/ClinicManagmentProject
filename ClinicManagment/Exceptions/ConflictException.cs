namespace ClinicManagment.Exceptions
{
    public class ConflictException :AppException
    {
        public ConflictException( string message):base(StatusCodes.Status409Conflict,message)
        {
            
        }
    }
}

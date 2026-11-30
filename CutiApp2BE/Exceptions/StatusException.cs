using CutiApp2.Enums;

namespace CutiApp2.Exceptions
{
    public class StatusException : Exception
    {
        public StatusException(EStatus status) : base($"isi status: {status} dan bukan pending.")
        {

        }
    }
}

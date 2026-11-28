namespace UniversityEventsConsole.Exceptions
{
    // Tədbir məlumatları qaydaları pozduqda atılan xüsusi exception
    public class InvalidEventException : Exception
    {
        public InvalidEventException(string message) : base(message)
        {
        }

        public InvalidEventException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
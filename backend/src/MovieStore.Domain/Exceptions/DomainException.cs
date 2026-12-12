namespace MovieStore.Domain.Exceptions
{
    public class DomainException(string message)
        : Exception(message)
    {
    }
}

namespace InnoclinicProfiles.Domain.Exceptions;

public class OfficeAlreadyExistsException : Exception
{
    public OfficeAlreadyExistsException() : base("Office already exists.") { }
}

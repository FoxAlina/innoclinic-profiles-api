namespace InnoclinicProfiles.Domain.Exceptions;

public class ProfileDoesNotExistException : Exception
{
    public ProfileDoesNotExistException():base("Profile does not exist.") { }
}

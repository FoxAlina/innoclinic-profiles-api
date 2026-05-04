using InnoclinicProfiles.Application.Interfaces;

namespace InnoclinicProfiles.Application.UseCases.Common;

public class CurrentUser : IUser
{
    public Guid Id { get; set; }
    public List<string>? Roles { get; set; }

}

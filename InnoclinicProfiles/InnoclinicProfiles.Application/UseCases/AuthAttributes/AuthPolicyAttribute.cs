using InnoclinicProfiles.Domain.Common;

namespace InnoclinicProfiles.Application.UseCases.AuthAttributes;


[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = true)]
public class AuthPolicyAttribute : Attribute
{
    public AuthPolicy[] Policies { get; }

    public AuthPolicyAttribute(params AuthPolicy[] policies)
    {
        Policies = policies;
    }
}

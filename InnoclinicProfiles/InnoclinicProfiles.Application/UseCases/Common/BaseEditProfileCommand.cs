using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace InnoclinicProfiles.Application.UseCases.Common;

public record BaseEditProfileCommand<T> : IRequest<BaseResponse<T>>
{
    [FromRoute(Name = "id")]
    public Guid Id { get; init; }
}

using Auth.Domain.Results;
using MediatR;

namespace Auth.Applicaton.Common;
public abstract class BaseRequest<TResponse> : IRequest<Result<TResponse>>
{
}

public abstract class BaseRequest : IRequest<Result>
{
}
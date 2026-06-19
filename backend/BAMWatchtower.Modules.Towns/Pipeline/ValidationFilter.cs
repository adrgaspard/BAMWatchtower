using BAMWatchtower.Core.Common;
using Microsoft.AspNetCore.Http;

namespace BAMWatchtower.Modules.Towns.Pipeline;

public class ValidationFilter<TRequest> : IEndpointFilter
{
    private readonly IRequestValidator<TRequest> _validator;

    public ValidationFilter(IRequestValidator<TRequest> validator)
    {
        _validator = validator;
    }

    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var request = context.Arguments.OfType<TRequest>().FirstOrDefault();
        if (request is not null)
        {
            var error = _validator.Validate(request);
            if (error is not null)
            {
                return Results.BadRequest(ApiResponse.Fail(error));
            }
        }

        return await next(context);
    }
}

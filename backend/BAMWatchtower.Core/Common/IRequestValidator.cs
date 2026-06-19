namespace BAMWatchtower.Core.Common;

public interface IRequestValidator<in TRequest>
{
    string? Validate(TRequest request);
}

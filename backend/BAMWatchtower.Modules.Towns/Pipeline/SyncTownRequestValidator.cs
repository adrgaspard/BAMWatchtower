using BAMWatchtower.Core.Common;
using BAMWatchtower.Modules.Towns.Dtos;

namespace BAMWatchtower.Modules.Towns.Pipeline;

public class SyncTownRequestValidator : IRequestValidator<SyncTownRequest>
{
    public string? Validate(SyncTownRequest request)
    {
        if (request.GestHordesTownId <= 0)
            return "GestHordesTownId must be greater than 0.";
        return null;
    }
}

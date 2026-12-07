using AddisEatsRestaurants.Api.Models.Ai;

namespace AddisEatsRestaurants.Api.Services.AiServices;

public interface IAiService
{
    Task<Classification> ClassifyComplaintAsync(string complaint, CancellationToken cancellationToken);
}
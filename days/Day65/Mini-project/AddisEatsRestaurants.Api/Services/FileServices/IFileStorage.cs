namespace AddisEatsRestaurants.Api.Services.FileServices;

public interface IFileStorage
{
    Task SaveAsync(Stream content, string fileName, CancellationToken cancellation);

    Task<Stream?> OpenAsync(string fileName, CancellationToken cancellation);
}
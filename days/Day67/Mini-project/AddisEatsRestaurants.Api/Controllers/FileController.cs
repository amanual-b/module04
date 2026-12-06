using AddisEatsRestaurants.Api.DTOs;
using AddisEatsRestaurants.Api.Services.FileServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace AddisEatsRestaurants.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class FileController : ControllerBase
{
    private readonly IFileStorage _storage;

    public FileController(IFileStorage storage)
    {  _storage = storage; }

    [HttpPost]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(5 * 1024 * 1024)]
    public async Task<ActionResult<UploadFileResponseDto>> Upload(IFormFile? file, CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest("Please select a file.");
        }

        if (file.Length > 5 * 1024 * 1024)
        {
            return BadRequest("Maximum file size is 5 MB.");
        }

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

        var allowedExtensions = new[]
        {
            ".jpg", ".jpeg", ".png", ".webp"
        };

        if (!allowedExtensions.Contains(extension))
        {
            return BadRequest("Only JPG, PNG, and Webp images are allowed");
        }

        var allowedContentType = new[]
        {
            "image/jpeg", "image/png", "image/webp"
        };

        if (!allowedContentType.Contains(file.ContentType))
        {
            return BadRequest("Invalid image content type.");
        }

        await using var stream = file.OpenReadStream();

        var header = new byte[12];

        var bytesRead = await stream.ReadAsync(header.AsMemory(), cancellationToken);

        var isValidImage = extension switch
        {
            ".jpg" or ".jpeg" =>
                bytesRead >= 3 &&
                header.Take(3).SequenceEqual(
                    new byte[] { 0xFF, 0xD8, 0xFF }),

            ".png" =>
            bytesRead >= 4 &&
            header.Take(4).SequenceEqual(
                new byte[] { 0x89, 0x50, 0x4E, 0x47 }),

            ".webp" =>
                bytesRead >= 12 &&
                header.Take(4).SequenceEqual(
                    new byte[] { 0x52, 0x49, 0x46, 0x46 }) &&
                header.Skip(8).Take(4).SequenceEqual(
                    new byte[] { 0x57, 0x45, 0x42, 0x50}),

            _=> false
        };
        
        if(!isValidImage)
        {
            return BadRequest("The upload file is not image.");
        }

        var storedFileName = $"{Guid.NewGuid():N}{extension}";

        stream.Position = 0;
        
        await _storage.SaveAsync(stream, storedFileName, cancellationToken);

        var response = new UploadFileResponseDto
        {
            FileName = storedFileName,
        };
        
        return CreatedAtAction(nameof(GetFile), new { fileName = storedFileName}, response);
    }

    [HttpGet("{fileName}")]
    public async Task<IActionResult> GetFile(string fileName, CancellationToken cancellationToken)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        
        var allowedExtensions = new[]
        {
            ".jpg", ".jpeg", ".png", ".webp"
        };

        var nameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);

        if(!Guid.TryParseExact(nameWithoutExtension, "N", out _) ||
            !allowedExtensions.Contains(extension))
        {
            return BadRequest("Invalid file reference.");
        }

        var stream = await _storage.OpenAsync(fileName, cancellationToken);

        if (stream is null)
        {
            return NotFound();
        }

        var contentType = extension switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".webp" => "image/webp",
            _ => "application/octet-stream"
        };

        Response.Headers.CacheControl = "public, max-age=604800";

        return File(stream, contentType);
    }
}
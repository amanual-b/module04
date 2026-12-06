using Microsoft.AspNetCore.Mvc;
using AddisEatsRestaurants.Api.DTOs.ComplaintDTOs;
using AddisEatsRestaurants.Api.Services.AiServices;
using AddisEatsRestaurants.Api.Models.Ai;

namespace AddisEats.Api.Controllers;

[ApiController]
[Route("ap1/v1/complaints")]
public class ComplaintsController : ControllerBase
{
    private readonly IAiService _aiService;

    public ComplaintsController(IAiService aiService)
    {
        _aiService = aiService;
    }

    [HttpPost("classify")]
    public async Task<ActionResult<Classification>> Classify([FromBody] ClassifyComplaintRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _aiService.ClassifyComplaintAsync(request.Complaint, cancellationToken);

            return Ok(result);
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            return Problem(
                statusCode: StatusCodes.Status504GatewayTimeout,
                title: "AI provider timeout",
                detail: "The AI service did not respond in time."
                );
        }
        catch (HttpRequestException)
        {
            return Problem(
                statusCode: StatusCodes.Status502BadGateway,
                title: "AI provider unavailable",
                detail: "The AI service did not process the request."
                );
        }
        catch (InvalidOperationException)
        {
            return Problem(
                statusCode: StatusCodes.Status502BadGateway,
                title: "Invalid AI response",
                detail: "The AI service returned un unusable response.."
                );
        }
    }
} 
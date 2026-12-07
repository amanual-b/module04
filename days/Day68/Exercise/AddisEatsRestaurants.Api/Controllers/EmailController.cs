using AddisEatsRestaurants.Api.Services.NotificationServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace AddisEatsRestaurants.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class EmailController : ControllerBase
{
    private readonly OrderConfirmationEmailService _emailService;

    public EmailController(OrderConfirmationEmailService emailService)
    {
        _emailService = emailService;
    }

    [AllowAnonymous]
    [HttpPost("order-confirmation")]
    public async Task<IActionResult> SendTestEmail(CancellationToken cancellationToken)
    {
        //var result = await _emailService.SendTestAsync(cancellationToken);

        //return Ok(result);

        var jobId = await _emailService.SendTestAsync(cancellationToken);

        return Accepted(new
        {
            JobId = jobId,
            Status = "Queued",
            Message = "Order confirmation email has been queued"
        });
    }
}